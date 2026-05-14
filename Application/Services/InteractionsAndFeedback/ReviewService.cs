using Application_Layer.Models.RequestDTO.ReviewController;
using Application_Layer.Models.RequestDTO.ReviewReactionController;
using Application_Layer.Models.ResponseDTO.ReviewController;
using Application_Layer.Models.ResponseDTO.ReviewReactionController;
using Application_Layer.Services.IdentityAndAccess;

namespace Application_Layer.Services.InteractionsAndFeedback;

public class ReviewService(
    ApplicationDbContext context,
    ICurrentUserService currentUserService) : IReviewService
{
    public async Task<Result<List<ReviewResponse>>> GetUserReviews(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var reviews = await context.Reviews.Include(x => x.Place)
            .ThenInclude(x => x.User)
            .Where(x => x.UserId == userId)
            .Where(x => x.User.Status == UserStatus.Active)
            .Select(x => new ReviewResponse
            {
                ReviewId = x.ReviewId,
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                RateValue = x.RateValue,
                CreatedAt = x.CreatedAt,
                Note = x.Note,
                ReactionCount = new ReviewReactionCount
                {
                    Likes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Like).Count(),
                    Dislikes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Dislike).Count()
                }
                
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return Result<List<ReviewResponse>>.Success(reviews);
    }

    public async Task<Result<List<ReviewResponse>>> GetMyReviews(int? placeId, int pageNumber = 1, int pageSize = 10)
    {
        var user = await currentUserService.GetUserAsync();
        if(!currentUserService.IsAuthenticatedAsync()) return Result<List<ReviewResponse>>.Unauthorized();

        var reviews = context.Reviews.Include(x => x.User)
            .Where(x => x.UserId == user!.Id)
            .Where(x => x.User.Status == UserStatus.Active);
        if (placeId != null)
        {
            reviews = reviews.Where(p => p.PlaceId == placeId);
        }

        var myRates = await reviews.Select(x => new ReviewResponse
        {
            ReviewId = x.ReviewId,
            PlaceId = x.PlaceId,
            PlaceName = x.Place.PlaceName,
            RateValue = x.RateValue,
            CreatedAt = x.CreatedAt,
            Note = x.Note,
            ReactionCount = new ReviewReactionCount
            {
                Likes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Like).Count(),
                Dislikes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Dislike).Count()
            }
        }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return Result<List<ReviewResponse>>.Success(myRates);
    }
    
    public async Task<Result<ReviewResponse>> GetReview(string rateId)
    {
        var review = await context.Reviews.Include(x => x.Place)
            .ThenInclude(x => x.User)
            // الشرط هنا يتطلب ان يكون المستخدم غير محظور ( شغال ) عشان يطلع حقه التعليق
            .Where(x => x.User.Status == UserStatus.Active)
            .Select(x => new ReviewResponse
            {
                ReviewId = x.ReviewId,
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                RateValue = x.RateValue,
                CreatedAt = x.CreatedAt,
                Note = x.Note,
                ReactionCount = new ReviewReactionCount
                {
                    Likes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Like).Count(),
                    Dislikes = x.ReviewReactions.Where(x=> x.Type == ReactionType.Dislike).Count()
                }
            })
            .FirstOrDefaultAsync(x => x.ReviewId.ToString() == rateId);
        if (review == null) return Result<ReviewResponse>.NotFound("لم يتم إجاد المطلوب");

        return Result<ReviewResponse>.Success(review);
    }

    public async Task<Result<ReviewResponse>> AddReview([Required(ErrorMessage = "يجب إدخال المعرف الخاص بالمحل")]int placeId, ReviewRequest model)
    {
        var user = await currentUserService.GetUserAsync();
        if (user == null) return Result<ReviewResponse>.Unauthorized();

        var placeExists = await context.Places.AnyAsync(p => p.PlaceId == placeId);
        if (!placeExists)
        {
            return Result.NotFound("المحل المطلوب غير موجود");
        }

        var hasAlreadyRated = await context.Reviews
            .AnyAsync(x => x.PlaceId == placeId && x.UserId == user.Id);

        if (hasAlreadyRated)
        {
            return Result.Conflict("لقد تم إضافة تعليق مسبقاً لهذا المحل الرجاء قم بحذف تعليقك السابق او قم بالتعديل عليه.");
        }

        context.Reviews.Add(new Review
        {
            UserId = user.Id,
            RateValue = model.RateValue,
            Note = model.Note,
            CreatedAt = DateTime.UtcNow,
            PlaceId = placeId,
        });
        var saveResult = await context.SaveChangesAsync() > 0;
        if (!saveResult)
        {
            return Result.Error("لقد حدث خطاء اثناء إضافة تعليقك، لم يتم الحفظ الرجاء قم بالمحاولة مرة اخرى.");
        }

        return Result.Success();
    }

    public async Task<Result<ReviewEditRequest>> EditReview(int reviewId, ReviewEditRequest model)
    {
        if (!currentUserService.IsAuthenticatedAsync())
        {
            return Result<ReviewEditRequest>.Unauthorized();
        }
        var review = await context.Reviews.Include(x => x.User).FirstOrDefaultAsync(x => x.ReviewId == reviewId);

        if (currentUserService.GetUserRole()![0] != "Admin" && review!.User.Id != currentUserService.GetUserId())
        {
            return Result.Forbidden();
        }

        if (review == null)
        {
            return Result.NotFound("التعليق المطلوب غير موجود");
        }

        review.Note = model.Note;
        review.RateValue = model.RateValue;


        var changes = await context.SaveChangesAsync();

        if (changes <= 0)
        {
            return Result.Error("حدث خطاء لم نتمكن من الحفظ");
        }

        return Result.Success(model);
    }

    public async Task<Result> DeleteReview(int reviewId)
    {
        if (!currentUserService.IsAuthenticatedAsync())
        {
            return Result.Unauthorized();
        }
        
        var review = await context.Reviews.Include(x => x.User).FirstOrDefaultAsync(x => x.ReviewId == reviewId);
        
        if (review == null)
        {
            return Result.NotFound("التعليق المطلوب غير موجود");
        }
        // الاستاذ قال في اخر اجتماع ان المستخدم ولا المالك يستطيع حذف تعليق فقط الادمن
        if (currentUserService.GetUserRole()![0] != "Admin")
        {
            return Result.Forbidden();
        }

        context.Reviews.Remove(review);
        if (await context.SaveChangesAsync() <= 0)
            return Result.Error("حدث خطاء لم نتمكن من الحفظ");
        await context.SaveChangesAsync();
        return Result.Success();
    }
    
    public async Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model)
    {
        var user = await currentUserService.GetUserAsync();
        if (user == null) return Result<ReviewReactionDto>.Unauthorized();

        // user need to be authenticated to access this endpoint and like a review. up

        var review = context.Reviews
            .FirstOrDefault(r => r.ReviewId == reviewId);

        if (review == null)
        {
            return Result<ReviewReactionDto>.NotFound("التعليق المطلوب غير موجود");
        }

        // what if the review itself not exists ? up

        var reviewReaction = context.ReviewReactions
            .FirstOrDefault(r => r.UserId == user.Id && r.ReviewId == reviewId);

        var countOfReactions = await context.ReviewReactions
            .Where(r => r.ReviewId == reviewId)
            .GroupBy(r => r.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToListAsync();

        //getting the reviewReaction. Up

        if (reviewReaction == null)
        {
            ReviewReaction rr = new ReviewReaction
            {
                ReviewId = reviewId,
                Type = model.ReactionType,
                UserId = user.Id
            };
            context.ReviewReactions.Add(rr);
            await context.SaveChangesAsync();
            var counts = await context.ReviewReactions
                .Where(r => r.ReviewId == reviewId)
                .GroupBy(r => r.Type)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
            {
                ReviewId = reviewId,
                State = model.ReactionType == ReactionType.Like
                    ? ReviewReactionStatus.Liked
                    : ReviewReactionStatus.Disliked,
                LikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Like)?.Count ?? 0,
                DislikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Dislike)?.Count ?? 0,
            });
        }

        // if reviewReaction not found add one and return the State dto to the user. Up

        if (reviewReaction.Type == model.ReactionType)
        {
            context.ReviewReactions.Remove(reviewReaction);
            await context.SaveChangesAsync();
            var counts = await context.ReviewReactions
                .Where(r => r.ReviewId == reviewId)
                .GroupBy(r => r.Type)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
                {
                    ReviewId = reviewId,
                    State = model.ReactionType == ReactionType.Like
                        ? ReviewReactionStatus.Unliked
                        : ReviewReactionStatus.Undisliked,
                    LikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Like)?.Count ?? 0,
                    DislikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Dislike)?.Count ?? 0,
                }
            );
        }

        // what if current reviewReaction and user engagement was equal? up
        if (reviewReaction.Type != model.ReactionType)
        {
            reviewReaction.Type = model.ReactionType;
            await context.SaveChangesAsync();
            var counts = await context.ReviewReactions
                .Where(r => r.ReviewId == reviewId)
                .GroupBy(r => r.Type)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
                {
                    ReviewId = reviewId,
                    State = model.ReactionType == ReactionType.Like
                        ? ReviewReactionStatus.Liked
                        : ReviewReactionStatus.Disliked,
                    LikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Like)?.Count ?? 0,
                    DislikesCount = counts.FirstOrDefault(c => c.Type == ReactionType.Dislike)?.Count ?? 0,
                }
            );
        }
        // what if current ReviewReaction and user engagement wasn't match ? up

        return Result<ReviewReactionDto>.Success(new ReviewReactionDto
            {
                ReviewId = reviewId,
                State = ReviewReactionStatus.NotExists,
                LikesCount = countOfReactions.FirstOrDefault(c => c.Type == ReactionType.Like)?.Count ?? 0,
                DislikesCount = countOfReactions.FirstOrDefault(c => c.Type == ReactionType.Dislike)?.Count ?? 0,
            }
        );
    }

    public async Task<Result<ReactionType>> EngagementType(int reviewId)
    {
        var user = await currentUserService.GetUserAsync();
        if (user == null) return Result<ReactionType>.Unauthorized();

        // user need to be authenticated to access this endpoint and like a review. up

        var review = context.Reviews
            .FirstOrDefault(r => r.ReviewId == reviewId);

        if (review == null)
        {
            return Result<ReactionType>.NotFound("لم يتم إجاد التعليق.");
        }

        var reviewReaction = context.ReviewReactions
            .FirstOrDefault(r => r.UserId == user.Id && r.ReviewId == reviewId);

        return reviewReaction == null
            ? Result<ReactionType>.NotFound("لم يتم إجاد التفاعل على التعليق.")
            : Result<ReactionType>.Success(reviewReaction.Type);
    }
}

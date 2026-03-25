using Application_Layer.MappingProfile;
using Application_Layer.Models.ReciveDTOs.RateController;
using Application_Layer.Models.ReciveDTOs.ReviewController;
using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Models.SendDTO.ReviewController;
using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class ReviewService(
    ApplicationDbContext context,
    ICurrentUserService currentUserService,
    IUrlProvider urlProvider) : IReviewService
{
    public async Task<Result<List<ReviewResponse>>> GetUserReviews(string userId, int pageNumber = 1, int pageSize = 10)
    {
        var rates = await context.Reviews.Include(x => x.Place)
            .ThenInclude(x => x.User)
            .Where(x => x.UserId == userId)
            .Where(x => x.User.Status == UserStatus.Active)
            .Select(x => new ReviewResponse
            {
                ReviewId = x.ReviewId,
                PlaceId = x.PlaceId,
                PlaceName = x.Place.PlaceName,
                RateValue = x.RateValue,
                CreatedAt = x.CreatedAt.ToString("yyyy/MM/dd"),
                Note = x.Note
            }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return Result<List<ReviewResponse>>.Success(rates);
    }

    public async Task<Result<List<ReviewResponse>>> GetMyRates(int? placeId, int pageNumber = 1, int pageSize = 10)
    {
        var user = await currentUserService.GetUserAsync();

        var rates = context.Reviews.Include(x => x.User)
            .Where(x => x.UserId == user!.Id)
            .Where(x => x.User.Status == UserStatus.Active);
        if (placeId != null)
        {
            rates = rates.Where(p => p.PlaceId == placeId);
        }

        var myRates = await rates.Select(x => new ReviewResponse
        {
            ReviewId = x.ReviewId,
            PlaceId = x.PlaceId,
            PlaceName = x.Place.PlaceName,
            RateValue = x.RateValue,
            CreatedAt = x.CreatedAt.ToString("yyyy/MM/dd"),
            Note = x.Note
        }).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
        return Result<List<ReviewResponse>>.Success(myRates);
    }

    public async Task<Result<ReviewResponse>> GetRate(string rateId)
    {
        var rate = await context.Reviews.Include(x => x.Place)
            .ThenInclude(x => x.User)
            .Where(x => x.User.Status == UserStatus.Active)
            .FirstOrDefaultAsync(x => x.ReviewId.ToString() == rateId);
        if (rate == null) return Result<ReviewResponse>.NotFound();

        return Result<ReviewResponse>.Success(rate.MapToRateResponse());
    }

    public async Task<Result<ReviewResponse>> AddRate(ReviewRequest model)
    {
        if (!currentUserService.IsAuthenticatedAsync())
        {
            return Result<ReviewResponse>.Unauthorized();
        }

        var user = await currentUserService.GetUserAsync();

        var placeExists = await context.Places.AnyAsync(p => p.PlaceId == model.PlaceId);
        if (!placeExists)
        {
            return Result.NotFound("The requested place was not found.");
        }

        var hasAlreadyRated = await context.Reviews
            .AnyAsync(x => x.PlaceId == model.PlaceId && x.UserId == user!.Id);

        if (hasAlreadyRated)
        {
            return Result.Conflict("You have already rated this place. Please edit or delete your existing rate.");
        }

        context.Reviews.Add(new Review
        {
            UserId = user!.Id,
            RateValue = model.RateValue,
            Note = model.Note,
            CreatedAt = DateTime.UtcNow,
            PlaceId = model.PlaceId,
        });
        var saveResult = await context.SaveChangesAsync() > 0;
        if (!saveResult)
        {
            return Result.Error("An error occurred while saving your rating. Please try again later.");
        }

        return Result.Success(new ReviewResponse
        {
            PlaceId = model.PlaceId,
            RateValue = model.RateValue,
            Note = model.Note,
        });
    }

    public async Task<Result<ReviewEditRequest>> EditRate(int rateId, ReviewEditRequest model)
    {
        var rate = await context.Reviews.FindAsync(rateId);

        if (rate == null)
        {
            return Result.NotFound($"Rate with ID {rateId} not found.");
        }

        rate.Note = model.Note;
        rate.RateValue = model.RateValue;


        var changes = await context.SaveChangesAsync();

        if (changes <= 0)
        {
            return Result.Error("Could not save to database.");
        }

        return Result.Success(model);
    }

    public async Task<Result> DeleteRate(int rateId)
    {
        var rate = await context.Reviews.FindAsync(rateId);
        if (rate == null)
            return Result.NotFound($"Rate with ID {rateId} not found.");


        context.Reviews.Remove(rate);
        if (await context.SaveChangesAsync() <= 0)
            return Result.Error("Could not save to database.");
        await context.SaveChangesAsync();
        return Result.Success();
    }

    public async Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, EngageToReviewDto model)
    {
        var user = await currentUserService.GetUserAsync();
        if (user == null) return Result<ReviewReactionDto>.Unauthorized("Authentication required.");

        // user need to be authenticated to access this endpoint and like a review. up

        var review = context.Reviews
            .FirstOrDefault(r => r.ReviewId == reviewId);

        if (review == null)
        {
            return Result<ReviewReactionDto>.NotFound("Review not found.");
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
        if (user == null) return Result<ReactionType>.Unauthorized("Authentication required.");

        // user need to be authenticated to access this endpoint and like a review. up

        var review = context.Reviews
            .FirstOrDefault(r => r.ReviewId == reviewId);

        if (review == null)
        {
            return Result<ReactionType>.NotFound("Review not found.");
        }

        var reviewReaction = context.ReviewReactions
            .FirstOrDefault(r => r.UserId == user.Id && r.ReviewId == reviewId);

        return reviewReaction == null
            ? Result<ReactionType>.NotFound("Reaction not found.")
            : Result<ReactionType>.Success(reviewReaction.Type);
    }
}
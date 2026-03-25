using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class ReviewReactionImplementation(ApplicationDbContext context,ICurrentUserService currentUser) : IReviewReaction
{
    public async Task<Result<ReviewReactionDto>> EngageToReview(int reviewId, ReactionType reactionType)
    {
        var user = await currentUser.GetUserAsync();
        if (user == null) return Result<ReviewReactionDto>.Unauthorized("Authentication required.");
        
        // user need to be authenticated to access this endpoint and like a review. up
        
        var review = context.Reviews
            .Include(review => review.ReviewReactions)
            .FirstOrDefault(r => r.ReviewId == reviewId);
        
        if (review == null)
        {
            return Result<ReviewReactionDto>.NotFound("Review not found.");
        }
        
        // what if the review itself not exists ? up
        
        var reviewReaction = context.ReviewReactions
            .FirstOrDefault(r => r.UserId == user.Id && r.ReviewId == reviewId);
        
        //getting the reviewReaction. Up
        
        if (reviewReaction == null)
        {
            ReviewReaction rr = new ReviewReaction
            {
                ReviewId = reviewId,
                Type = reactionType,
                UserId = user.Id
            };
            context.ReviewReactions.Add(rr);
            await context.SaveChangesAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
            {
                ReviewId = reviewId,
                State = reactionType == ReactionType.Like ? ReviewReactionStatus.Liked : ReviewReactionStatus.Disliked,
                LikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Like && r.ReviewId == reviewId),
                DislikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Dislike && r.ReviewId == reviewId),
            });
        }
        
        // if reviewReaction not found add one and return the State dto to the user. Up

        if (reviewReaction.Type == reactionType)
        {
            context.ReviewReactions.Remove(reviewReaction);
            await context.SaveChangesAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
                {
                    ReviewId = reviewId,
                    State = reactionType == ReactionType.Like ? ReviewReactionStatus.Unliked : ReviewReactionStatus.Undisliked,
                    LikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Like && r.ReviewId == reviewId),
                    DislikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Dislike && r.ReviewId == reviewId),
                }
            );
        }
        // what if current reviewReaction and user engagement was equal? up
        if (reviewReaction.Type != reactionType)
        {
            reviewReaction.Type = reactionType;
            await context.SaveChangesAsync();
            return Result<ReviewReactionDto>.Success(new ReviewReactionDto
                {
                    ReviewId = reviewId,
                    State = reactionType == ReactionType.Like ? ReviewReactionStatus.Liked : ReviewReactionStatus.Disliked,
                    LikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Like && r.ReviewId == reviewId),
                    DislikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Dislike && r.ReviewId == reviewId),
                }
            );
        }
        // what if current ReviewReaction and user engagement wasn't match ? up
        return Result<ReviewReactionDto>.Success(new ReviewReactionDto
            {
                ReviewId = reviewId,
                State = ReviewReactionStatus.NotExists,
                LikesCount = context.ReviewReactions.Count(r => r.Type == ReactionType.Like && r.ReviewId == reviewId),
                DislikesCount =
                    context.ReviewReactions.Count(r => r.Type == ReactionType.Dislike && r.ReviewId == reviewId),
            }
        );
    }

    public async Task<Result<ReactionType>> EngagementType(int reviewId)
    {
        var user = await currentUser.GetUserAsync();
        if (user == null) return Result<ReactionType>.Unauthorized("Authentication required.");
        
        // user need to be authenticated to access this endpoint and like a review. up
        
        var review = context.Reviews
            .Include(review => review.ReviewReactions)
            .FirstOrDefault(r => r.ReviewId == reviewId);
        
        if (review == null)
        {
            return Result<ReactionType>.NotFound("Review not found.");
        }
        var reviewReaction = context.ReviewReactions
            .FirstOrDefault(r => r.UserId == user.Id && r.ReviewId == reviewId);
        
        return reviewReaction == null ? Result<ReactionType>.NotFound("Reaction not found.") :
            Result<ReactionType>.Success(reviewReaction.Type);
    }
}
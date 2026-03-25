using Application_Layer.Models.ReciveDTOs.ReviewReactionController;
using Application_Layer.Models.SendDTO.ReviewReactionController;
using Ardalis.Result;
using Domain_Layer.Entities;
using Domain_Layer.Enums;
using Microsoft.EntityFrameworkCore;
using Persistence_Layer.Persistence;

namespace Application_Layer.Services.Impl;

public class ReviewReactionImplementation(ApplicationDbContext context,ICurrentUserService currentUser) : IReviewReaction
{
    public async Task<Result<ReviewReactionDto>> EngageToReview(int reviewId,EngageToReviewDto model)
    {
        var user = await currentUser.GetUserAsync();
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
                State = model.ReactionType == ReactionType.Like ? ReviewReactionStatus.Liked : ReviewReactionStatus.Disliked,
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
                    State = model.ReactionType == ReactionType.Like ? ReviewReactionStatus.Unliked : ReviewReactionStatus.Undisliked,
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
                    State = model.ReactionType == ReactionType.Like ? ReviewReactionStatus.Liked : ReviewReactionStatus.Disliked,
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
        var user = await currentUser.GetUserAsync();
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
        
        return reviewReaction == null ? Result<ReactionType>.NotFound("Reaction not found.") :
            Result<ReactionType>.Success(reviewReaction.Type);
    }
}
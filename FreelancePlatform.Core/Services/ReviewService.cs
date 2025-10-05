using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;
using FreelancePlatform.Core.Persistence;

namespace FreelancePlatform.Core.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviews;

    public ReviewService(IReviewRepository reviews)
    {
        _reviews = reviews;
    }

    public async Task<Review> LeaveReviewAsync(Guid projectId, Guid clientUserId, Guid freelancerUserId, int rating, string comment)
    {
        if (rating < 1 || rating > 5) throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
        var review = new Review
        {
            ProjectId = projectId,
            ClientUserId = clientUserId,
            FreelancerUserId = freelancerUserId,
            Rating = rating,
            Comment = comment.Trim()
        };
        return await _reviews.AddAsync(review);
    }

    public Task<IReadOnlyList<Review>> GetFreelancerReviewsAsync(Guid freelancerUserId) => _reviews.GetByFreelancerAsync(freelancerUserId);
}

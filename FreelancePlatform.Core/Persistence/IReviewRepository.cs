using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence;

public interface IReviewRepository : IRepository<Review>
{
    Task<IReadOnlyList<Review>> GetByFreelancerAsync(Guid freelancerUserId);
    Task<IReadOnlyList<Review>> GetByProjectAsync(Guid projectId);
}

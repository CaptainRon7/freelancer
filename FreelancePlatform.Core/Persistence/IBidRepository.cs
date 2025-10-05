using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence;

public interface IBidRepository : IRepository<Bid>
{
    Task<IReadOnlyList<Bid>> GetByProjectAsync(Guid projectId);
    Task<IReadOnlyList<Bid>> GetByFreelancerAsync(Guid freelancerUserId);
}

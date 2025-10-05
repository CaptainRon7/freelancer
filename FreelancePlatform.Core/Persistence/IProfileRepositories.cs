using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence;

public interface IFreelancerProfileRepository : IRepository<FreelancerProfile>
{
    Task<FreelancerProfile?> GetByUserIdAsync(Guid userId);
}

public interface IClientProfileRepository : IRepository<ClientProfile>
{
    Task<ClientProfile?> GetByUserIdAsync(Guid userId);
}

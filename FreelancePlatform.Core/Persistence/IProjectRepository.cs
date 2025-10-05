using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence;

public interface IProjectRepository : IRepository<Project>
{
    Task<IReadOnlyList<Project>> GetByClientAsync(Guid clientUserId);
}

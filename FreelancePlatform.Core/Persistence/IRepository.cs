using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FreelancePlatform.Core.Persistence;

public interface IRepository<T>
{
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(Guid id);
    Task<T?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<T>> GetAllAsync();
}

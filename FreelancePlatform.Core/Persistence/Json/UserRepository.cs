using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence.Json;

public class UserRepository : IUserRepository
{
    private readonly JsonFileStore<User> _store;

    public UserRepository(string filePath)
    {
        _store = new JsonFileStore<User>(filePath);
    }

    public async Task<User> AddAsync(User entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(User entity)
    {
        var all = await _store.LoadAsync();
        var idx = all.FindIndex(u => u.Id == entity.Id);
        if (idx >= 0) all[idx] = entity;
        await _store.SaveAsync(all);
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        all = all.Where(u => u.Id != id).ToList();
        await _store.SaveAsync(all);
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(u => u.Id == id);
    }

    public async Task<IReadOnlyList<User>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<User?> GetByUsernameAsync(string username)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
    }
}

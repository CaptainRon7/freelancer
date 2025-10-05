using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence.Json;

public class FreelancerProfileRepository : IFreelancerProfileRepository
{
    private readonly JsonFileStore<FreelancerProfile> _store;

    public FreelancerProfileRepository(string filePath)
    {
        _store = new JsonFileStore<FreelancerProfile>(filePath);
    }

    public async Task<FreelancerProfile> AddAsync(FreelancerProfile entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(FreelancerProfile entity)
    {
        var all = await _store.LoadAsync();
        var idx = all.FindIndex(p => p.Id == entity.Id);
        if (idx >= 0) all[idx] = entity;
        await _store.SaveAsync(all);
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        all = all.Where(p => p.Id != id).ToList();
        await _store.SaveAsync(all);
    }

    public async Task<FreelancerProfile?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(p => p.Id == id);
    }

    public async Task<IReadOnlyList<FreelancerProfile>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<FreelancerProfile?> GetByUserIdAsync(Guid userId)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(p => p.UserId == userId);
    }
}

public class ClientProfileRepository : IClientProfileRepository
{
    private readonly JsonFileStore<ClientProfile> _store;

    public ClientProfileRepository(string filePath)
    {
        _store = new JsonFileStore<ClientProfile>(filePath);
    }

    public async Task<ClientProfile> AddAsync(ClientProfile entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(ClientProfile entity)
    {
        var all = await _store.LoadAsync();
        var idx = all.FindIndex(p => p.Id == entity.Id);
        if (idx >= 0) all[idx] = entity;
        await _store.SaveAsync(all);
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        all = all.Where(p => p.Id != id).ToList();
        await _store.SaveAsync(all);
    }

    public async Task<ClientProfile?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(p => p.Id == id);
    }

    public async Task<IReadOnlyList<ClientProfile>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<ClientProfile?> GetByUserIdAsync(Guid userId)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(p => p.UserId == userId);
    }
}

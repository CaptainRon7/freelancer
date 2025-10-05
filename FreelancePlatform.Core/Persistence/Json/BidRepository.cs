using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence.Json;

public class BidRepository : IBidRepository
{
    private readonly JsonFileStore<Bid> _store;

    public BidRepository(string filePath)
    {
        _store = new JsonFileStore<Bid>(filePath);
    }

    public async Task<Bid> AddAsync(Bid entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(Bid entity)
    {
        var all = await _store.LoadAsync();
        var idx = all.FindIndex(b => b.Id == entity.Id);
        if (idx >= 0) all[idx] = entity;
        await _store.SaveAsync(all);
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        all = all.Where(b => b.Id != id).ToList();
        await _store.SaveAsync(all);
    }

    public async Task<Bid?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(b => b.Id == id);
    }

    public async Task<IReadOnlyList<Bid>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<IReadOnlyList<Bid>> GetByProjectAsync(Guid projectId)
    {
        var all = await _store.LoadAsync();
        return all.Where(b => b.ProjectId == projectId).ToList();
    }

    public async Task<IReadOnlyList<Bid>> GetByFreelancerAsync(Guid freelancerUserId)
    {
        var all = await _store.LoadAsync();
        return all.Where(b => b.FreelancerUserId == freelancerUserId).ToList();
    }
}

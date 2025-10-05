using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence.Json;

public class ReviewRepository : IReviewRepository
{
    private readonly JsonFileStore<Review> _store;

    public ReviewRepository(string filePath)
    {
        _store = new JsonFileStore<Review>(filePath);
    }

    public async Task<Review> AddAsync(Review entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(Review entity)
    {
        var all = await _store.LoadAsync();
        var idx = all.FindIndex(r => r.Id == entity.Id);
        if (idx >= 0) all[idx] = entity;
        await _store.SaveAsync(all);
    }

    public async Task DeleteAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        all = all.Where(r => r.Id != id).ToList();
        await _store.SaveAsync(all);
    }

    public async Task<Review?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(r => r.Id == id);
    }

    public async Task<IReadOnlyList<Review>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<IReadOnlyList<Review>> GetByFreelancerAsync(Guid freelancerUserId)
    {
        var all = await _store.LoadAsync();
        return all.Where(r => r.FreelancerUserId == freelancerUserId).ToList();
    }

    public async Task<IReadOnlyList<Review>> GetByProjectAsync(Guid projectId)
    {
        var all = await _store.LoadAsync();
        return all.Where(r => r.ProjectId == projectId).ToList();
    }
}

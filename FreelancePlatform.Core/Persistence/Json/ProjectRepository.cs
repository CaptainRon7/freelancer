using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;

namespace FreelancePlatform.Core.Persistence.Json;

public class ProjectRepository : IProjectRepository
{
    private readonly JsonFileStore<Project> _store;

    public ProjectRepository(string filePath)
    {
        _store = new JsonFileStore<Project>(filePath);
    }

    public async Task<Project> AddAsync(Project entity)
    {
        var all = await _store.LoadAsync();
        all.Add(entity);
        await _store.SaveAsync(all);
        return entity;
    }

    public async Task UpdateAsync(Project entity)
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

    public async Task<Project?> GetByIdAsync(Guid id)
    {
        var all = await _store.LoadAsync();
        return all.FirstOrDefault(p => p.Id == id);
    }

    public async Task<IReadOnlyList<Project>> GetAllAsync()
    {
        return await _store.LoadAsync();
    }

    public async Task<IReadOnlyList<Project>> GetByClientAsync(Guid clientUserId)
    {
        var all = await _store.LoadAsync();
        return all.Where(p => p.ClientUserId == clientUserId).ToList();
    }
}

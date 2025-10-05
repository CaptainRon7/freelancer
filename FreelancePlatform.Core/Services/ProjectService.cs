using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;
using FreelancePlatform.Core.Persistence;

namespace FreelancePlatform.Core.Services;

public class ProjectService
{
    private readonly IProjectRepository _projects;

    public ProjectService(IProjectRepository projects)
    {
        _projects = projects;
    }

    public async Task<Project> PostProjectAsync(Guid clientUserId, string title, string description, decimal budget, DateTime? deadline, IEnumerable<string> requiredSkills)
    {
        var project = new Project
        {
            ClientUserId = clientUserId,
            Title = title.Trim(),
            Description = description.Trim(),
            Budget = budget,
            Deadline = deadline,
            RequiredSkills = requiredSkills.Select(s => s.Trim()).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            Status = ProjectStatus.Open
        };
        return await _projects.AddAsync(project);
    }

    public async Task<IReadOnlyList<Project>> BrowseOpenProjectsAsync(IEnumerable<string> freelancerSkills)
    {
        var all = await _projects.GetAllAsync();
        var skillSet = new HashSet<string>(freelancerSkills.Select(s => s.Trim()), StringComparer.OrdinalIgnoreCase);
        return all.Where(p => p.Status == ProjectStatus.Open && (p.RequiredSkills.Count == 0 || p.RequiredSkills.Any(rs => skillSet.Contains(rs)))).ToList();
    }

    public Task<IReadOnlyList<Project>> GetClientProjectsAsync(Guid clientUserId) => _projects.GetByClientAsync(clientUserId);

    public async Task MarkProjectInProgressAsync(Project project, Guid freelancerUserId, Guid winningBidId)
    {
        project.Status = ProjectStatus.InProgress;
        project.AwardedFreelancerUserId = freelancerUserId;
        project.WinningBidId = winningBidId;
        await _projects.UpdateAsync(project);
    }

    public async Task CompleteProjectAsync(Project project)
    {
        project.Status = ProjectStatus.Completed;
        await _projects.UpdateAsync(project);
    }
}

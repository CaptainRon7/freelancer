using System;
using System.Collections.Generic;

namespace FreelancePlatform.Core.Models;

public class Project
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClientUserId { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public DateTime? Deadline { get; set; }
    public List<string> RequiredSkills { get; set; } = new();

    public ProjectStatus Status { get; set; } = ProjectStatus.Open;
    public Guid? AwardedFreelancerUserId { get; set; }
    public Guid? WinningBidId { get; set; }
}

public enum ProjectStatus
{
    Open = 0,
    Awarded = 1,
    InProgress = 2,
    Completed = 3,
    Closed = 4
}

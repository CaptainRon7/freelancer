using System;
using System.Collections.Generic;

namespace FreelancePlatform.Core.Models;

public class FreelancerProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }

    public string DisplayName { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public string ExpertiseSummary { get; set; } = string.Empty;
    public List<PortfolioItem> Portfolio { get; set; } = new();
    public List<PastWorkItem> PastWork { get; set; } = new();
}

public class PortfolioItem
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Link { get; set; }
}

public class PastWorkItem
{
    public string ProjectName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime? CompletedOn { get; set; }
}

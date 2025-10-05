using System;

namespace FreelancePlatform.Core.Models;

public class Bid
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Guid FreelancerUserId { get; set; }

    public decimal Amount { get; set; }
    public string ProposalText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public BidStatus Status { get; set; } = BidStatus.Submitted;
}

public enum BidStatus
{
    Submitted = 0,
    Accepted = 1,
    Rejected = 2,
    Withdrawn = 3
}

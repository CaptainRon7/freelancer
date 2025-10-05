using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;
using FreelancePlatform.Core.Persistence;

namespace FreelancePlatform.Core.Services;

public class BidService
{
    private readonly IBidRepository _bids;
    private readonly IProjectRepository _projects;

    public BidService(IBidRepository bids, IProjectRepository projects)
    {
        _bids = bids;
        _projects = projects;
    }

    public async Task<Bid> SubmitBidAsync(Guid projectId, Guid freelancerUserId, decimal amount, string proposalText)
    {
        var bid = new Bid
        {
            ProjectId = projectId,
            FreelancerUserId = freelancerUserId,
            Amount = amount,
            ProposalText = proposalText.Trim()
        };
        return await _bids.AddAsync(bid);
    }

    public Task<IReadOnlyList<Bid>> GetProjectBidsAsync(Guid projectId) => _bids.GetByProjectAsync(projectId);

    public Task<IReadOnlyList<Bid>> GetFreelancerBidsAsync(Guid freelancerUserId) => _bids.GetByFreelancerAsync(freelancerUserId);

    public async Task AcceptBidAsync(Project project, Bid bid)
    {
        bid.Status = BidStatus.Accepted;
        await _bids.UpdateAsync(bid);

        var otherBids = (await _bids.GetByProjectAsync(project.Id)).Where(b => b.Id != bid.Id).ToList();
        foreach (var b in otherBids)
        {
            if (b.Status == BidStatus.Submitted)
            {
                b.Status = BidStatus.Rejected;
                await _bids.UpdateAsync(b);
            }
        }

        await _projects.UpdateAsync(project);
    }
}

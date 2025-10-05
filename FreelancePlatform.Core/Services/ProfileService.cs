using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;
using FreelancePlatform.Core.Persistence;

namespace FreelancePlatform.Core.Services;

public class ProfileService
{
    private readonly IFreelancerProfileRepository _freelancers;
    private readonly IClientProfileRepository _clients;

    public ProfileService(IFreelancerProfileRepository freelancers, IClientProfileRepository clients)
    {
        _freelancers = freelancers;
        _clients = clients;
    }

    public async Task<FreelancerProfile> UpsertFreelancerProfileAsync(Guid userId, string displayName, IEnumerable<string> skills, string expertiseSummary)
    {
        var existing = await _freelancers.GetByUserIdAsync(userId);
        var profile = existing ?? new FreelancerProfile { UserId = userId };
        profile.DisplayName = displayName.Trim();
        profile.Skills = skills.Select(s => s.Trim()).Where(s => s.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        profile.ExpertiseSummary = expertiseSummary.Trim();

        if (existing == null) return await _freelancers.AddAsync(profile);
        await _freelancers.UpdateAsync(profile);
        return profile;
    }

    public async Task<ClientProfile> UpsertClientProfileAsync(Guid userId, string contactName, string email, string? phone, string? company)
    {
        var existing = await _clients.GetByUserIdAsync(userId);
        var profile = existing ?? new ClientProfile { UserId = userId };
        profile.ContactName = contactName.Trim();
        profile.Email = email.Trim();
        profile.Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
        profile.Company = string.IsNullOrWhiteSpace(company) ? null : company.Trim();

        if (existing == null) return await _clients.AddAsync(profile);
        await _clients.UpdateAsync(profile);
        return profile;
    }
}

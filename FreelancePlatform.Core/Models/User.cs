using System;

namespace FreelancePlatform.Core.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public Role Role { get; set; }

    public Guid? FreelancerProfileId { get; set; }
    public Guid? ClientProfileId { get; set; }
}

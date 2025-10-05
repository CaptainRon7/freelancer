using System;
using System.Threading.Tasks;
using FreelancePlatform.Core.Models;
using FreelancePlatform.Core.Persistence;
using FreelancePlatform.Core.Security;
using FreelancePlatform.Core.Util;

namespace FreelancePlatform.Core.Services;

public class AuthService
{
    private readonly IUserRepository _users;

    public AuthService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<Result<User>> RegisterAsync(string username, string password, Role role)
    {
        username = username.Trim();
        if (string.IsNullOrWhiteSpace(username))
            return Result<User>.Fail("Username is required.");

        var (ok, error) = PasswordValidator.Validate(password);
        if (!ok) return Result<User>.Fail(error!);

        var existing = await _users.GetByUsernameAsync(username);
        if (existing != null)
            return Result<User>.Fail("Username already exists. Choose another.");

        var (salt, hash) = PasswordHasher.HashPassword(password);
        var user = new User
        {
            Username = username,
            PasswordSalt = salt,
            PasswordHash = hash,
            Role = role
        };
        await _users.AddAsync(user);
        return Result<User>.Ok(user);
    }

    public async Task<Result<User>> LoginAsync(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            return Result<User>.Fail("Username and password are required.");

        var user = await _users.GetByUsernameAsync(username);
        if (user == null)
            return Result<User>.Fail("Invalid username or password.");

        if (!PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash))
            return Result<User>.Fail("Invalid username or password.");

        return Result<User>.Ok(user);
    }
}

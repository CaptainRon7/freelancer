using System.Text.RegularExpressions;

namespace FreelancePlatform.Core.Security;

public static class PasswordValidator
{
    // 8-12 chars, at least one lowercase and one uppercase
    private static readonly Regex LengthRegex = new("^.{8,12}$");
    private static readonly Regex LowerRegex = new("[a-z]");
    private static readonly Regex UpperRegex = new("[A-Z]");

    public static (bool IsValid, string? Error) Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password is required.");
        if (!LengthRegex.IsMatch(password))
            return (false, "Password must be 8-12 characters long.");
        if (!LowerRegex.IsMatch(password))
            return (false, "Password must contain at least one lowercase letter.");
        if (!UpperRegex.IsMatch(password))
            return (false, "Password must contain at least one uppercase letter.");
        return (true, null);
    }
}

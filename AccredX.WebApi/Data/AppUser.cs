namespace AccredX.WebApi.Data;

/// <summary>Persisted user account. Roles: Admin | User.</summary>
public class AppUser
{
    public int      Id           { get; set; }
    public string   Username     { get; set; } = string.Empty;
    public string   Email        { get; set; } = string.Empty;
    public string   PasswordHash { get; set; } = string.Empty;
    public string   FirstName    { get; set; } = string.Empty;
    public string   LastName     { get; set; } = string.Empty;
    public string   Role         { get; set; } = UserRoles.User;
    public bool     IsActive     { get; set; } = true;
    public DateTime CreatedAt    { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User  = "User";
}

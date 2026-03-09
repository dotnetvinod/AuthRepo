namespace DarshanaTech.AuthWebAPI.Entities;

/// <summary>
/// User stored in auth database. Supports SuperAdmin and other roles.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "SuperAdmin";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

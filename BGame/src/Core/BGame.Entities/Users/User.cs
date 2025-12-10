using BGame.Entities.Users.RecoveryOpportunities;

namespace BGame.Entities.Users;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
    public required string InviteCode { get; set; }
    public string? NationalCode { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Avatar { get; set; }

    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsComplete { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public HashSet<RecoveryOpportunity> RecoveryOpportunities { get; set; } = [];
    public HashSet<UserRole> Roles { get; set; } = [];
}
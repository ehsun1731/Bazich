using BGame.Entities.Users.RecoveryOpportunities;
using BGame.Entities.Users.UserRoles;

namespace BGame.Entities.Users;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreationAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public RecoveryOpportunity RecoveryOpportunity { get; set; } = default!;
    public List<UserRole> Roles { get; set; } = [];
}
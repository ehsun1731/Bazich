using BGame.Entities.Users.Roles;

namespace BGame.Entities.Users.UserRoles;

public class UserRole
{
    public required string UserId { get; set; }
    public User User { get; set; } = default!;
    
    public required int RoleId { get; set; }
    public Role Role { get; set; } = default!;
}
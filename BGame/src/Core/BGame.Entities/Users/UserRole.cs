using BGame.Entities.Users.Roles;

namespace BGame.Entities.Users;

public class UserRole
{
    public string UserId { get; set; } = default!;
    public User User { get; set; } = default!;
    
    public int RoleId { get; set; }
    public Role Role { get; set; } = default!;
}
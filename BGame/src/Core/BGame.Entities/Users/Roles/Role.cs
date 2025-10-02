using BGame.Entities.Users.UserRoles;

namespace BGame.Entities.Users.Roles;

public class Role
{
    public int Id { get; set; }
    public required string Title{ get; set; }
    public List<UserRole> UserRoles { get; set; } = [];
}
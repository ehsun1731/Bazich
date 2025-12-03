namespace BGame.Entities.Users.Roles;

public class Role
{
    public int Id { get; set; }
    public required string Title{ get; set; }
    public HashSet<UserRole> UserRoles { get; set; } = [];
}
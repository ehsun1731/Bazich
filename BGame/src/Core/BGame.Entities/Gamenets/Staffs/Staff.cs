using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets.Staffs.StaffRoles;

namespace BGame.Entities.Gamenets.Staffs;

public class Staff
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public long GamenetId { get; set; }
    public Gamenet Gamenet { get; set; } = default!;
    public StaffRole StaffRole { get; set; }
}
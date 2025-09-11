using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Games;
using BGame.Entities.Participations;
using BGame.Entities.Utils;

namespace BGame.Entities.Gamers;

public class Gamer
{
    public int Id { get; set; }
    public required string UserId { get; set; }
    public string NickName { get; set; } = default!;
    public int Rank { get; set; }
    public int XP { get; set; }
    public int LocationId { get; set; }
    public Gender Gender { get; set; }
    public string? Avatar { get; set; }
    public GamePlatform GamePlatform { get; set; }
    public DateOnly BirthDateTime { get; set; }
    public bool IsLocked { get; set; }
    public bool IsDeleted { get; set; }
    public List<GamerGame> Games { get; set; } = [];
    public List<Participation> Participations { get; set; } = [];
} 
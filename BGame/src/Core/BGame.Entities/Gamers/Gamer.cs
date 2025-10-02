using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Entities.Participations;
using BGame.Entities.Utils;

namespace BGame.Entities.Gamers;

public class Gamer
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public string NickName { get; set; } = default!;
    public int Rank { get; set; }
    public int Xp { get; set; }
    public int CityId { get; set; }
    public string InviteCode { get; set; } = default!;
    public string? Avatar { get; set; }
    public bool IsLocked { get; set; }
    public bool IsDeleted { get; set; }
    public int PlatformId { get; set; }
    public Platform Platform { get; set; } = default!;
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
    public List<GamerGame> Games { get; set; } = [];
    public List<Participation> Participations { get; set; } = [];
}
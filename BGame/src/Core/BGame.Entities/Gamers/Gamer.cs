using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamers.GamerProperties;
using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Entities.Infrastructure.Enums;
using BGame.Entities.Participations;

namespace BGame.Entities.Gamers;

public class Gamer
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public string NickName { get; set; } = default!;
    public int Rank { get; set; }
    public int CityId { get; set; }
    public string InviteCode { get; set; } = default!;
    public string? Avatar { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
    public GamerExperience Experience { get; set; } = new();
    public List<GamerPlatform> Platforms { get; set; } = [];
    public List<GamerGame> Games { get; set; } = [];
    public List<Participation> Participations { get; set; } = [];
}
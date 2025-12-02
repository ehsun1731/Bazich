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
    public required string UserId { get; set; }
    public required string NickName { get; set; }
    public int Rank { get; set; }
    public int? CityId { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public Gender Gender { get; set; }
    public DateOnly BirthDate { get; set; }
    public GamerExperience Experience { get; set; } = new();
    public HashSet<GamerPlatform> Platforms { get; set; } = [];
    public HashSet<GamerGame> Games { get; set; } = [];
    public HashSet<Participation> Participations { get; set; } = [];
}
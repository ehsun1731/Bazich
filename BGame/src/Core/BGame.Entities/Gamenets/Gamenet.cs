using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Gamenets.Staffs;
using BGame.Entities.Games;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Entities.Locations;
using BGame.Entities.Tournaments;

namespace BGame.Entities.Gamenets;

public class Gamenet
{
    public int Id { get; set; }
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Licence { get; set; } = default!;
    public string NationalCode { get; set; } = default!;
    public int Xp { get; set; }
    public int Rank { get; set; }
    public string? Description { get; set; }
    public string? LandLinePhone { get; set; }
    public string? Avatar { get; set; }
    public string? BigPoster { get; set; } 
    public bool IsValid { get; set; }
    public bool IsDeleted { get; set; }
    public GamenetDirection Direction { get; set; } = default!;
    public GamenetPlatformCount GamenetPlatformCount { get; set; } = default!;
    public List<GamenetGame> Games { get; set; } = [];
    public List<Staff> Staffs { get; set; } = [];
    public List<Tournament> Tournaments { get; set; } = [];
}
using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Gamenets.GamenetWorkSchedules;
using BGame.Entities.Gamenets.Staffs;
using BGame.Entities.Games;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Entities.Locations;
using BGame.Entities.Tournaments;

namespace BGame.Entities.Gamenets;

public class Gamenet
{
    public long Id { get; set; }
    public string UserId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Licence { get; set; } = default!;
    public int Xp { get; set; } 
    public int Rank { get; set; } 
    public string? Description { get; set; }
    public string? LandLinePhone { get; set; }
    public bool IsValid { get; set; } 
    public bool IsDeleted { get; set; }
    public GamenetDirection Direction { get; set; } = new();
    public HashSet<GamenetBigPoster> BigPosters { get; set; } = [];
    public HashSet<GamenetPlatformCount> Platforms { get; set; } = [];
    public HashSet<GamenetGame> Games { get; set; } = [];
    public HashSet<Staff> Staffs { get; set; } = [];
    public HashSet<Tournament> Tournaments { get; set; } = [];
    public HashSet<GamenetFacility> Facilities { get; set; } = [];
    public HashSet<GamenetWorkSchedule> GamenetWorkSchedules { get; set; } =[];
}
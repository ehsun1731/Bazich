using BGame.Entities.Gamers;
using BGame.Entities.Tournaments;

namespace BGame.Entities.Participations;

public class Participation
{
    public long GamerId { get; set; }
    public Gamer Gamer { get; set; } = default!;
    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; } = default!;
    public int? EarnedXp { get; set; }
    public bool IsCanceled { get; set; }
    public bool IsReady { get; set; }
} 
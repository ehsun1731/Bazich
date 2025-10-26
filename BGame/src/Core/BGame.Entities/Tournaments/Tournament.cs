using System.Reflection.Metadata.Ecma335;
using BGame.Entities.Gamenets;
using BGame.Entities.Games;
using BGame.Entities.Participations;
using BGame.Entities.Tournaments.Matches;
using BGame.Entities.Tournaments.Matches;
using BGame.Entities.Tournaments.TournamentTeams;
using BGame.Entities.Tournaments.TournamentTypes;

namespace BGame.Entities.Tournaments;

public class Tournament
{
    public int Id { get; set; }
    public required string Title{ get; set; }
    public TournamentType Type { get; set; }
    public int Capacity { get; set; }
    public int GameId { get; set; }
    public long GamnetId { get; set; }
    public Gamenet Gamenet { get; set; } = default!;
    public int RewardXP { get; set; }
    public int CreationXP { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }
    public bool IsActive { get; set; }
    public List<Participation> Participations { get; set; } = [];
    public List<TournamentTeam> Teams { get; set; } = [];
    public List<Match> Matches { get; set; } = [];
}
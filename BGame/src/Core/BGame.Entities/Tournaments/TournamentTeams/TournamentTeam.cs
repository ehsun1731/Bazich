namespace BGame.Entities.Tournaments.TournamentTeams;

public class TournamentTeam
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public int? Place { get; set; }
    public int GamerId { get; set; }
    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; } = default!;
}
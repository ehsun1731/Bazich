using BGame.Entities.Tournaments.Matches.MatchResults;
using BGame.Entities.Tournaments.Matches.MatchStatuses;

namespace BGame.Entities.Tournaments.Matches;

public class Match
{
    public int Id { get; set; }
    public int? TeamOneId { get; set; }
    public int? TeamTwoId { get; set; }
    public MatchResult? Result { get; set; }
    public int? ScoreTeamOne { get; set; }
    public int? ScoreTeamTwo { get; set; }
    public MatchStatus? MatchStatus { get; set; }
    public MatchResultSelected? TeamOneSelectedResult { get; set; }
    public MatchResultSelected? TeamTwoSelectedResult { get; set; }
    public bool IsTeamOneReady { get; set; }
    public bool IsTeamTwoReady { get; set; }
    public int TournamentId { get; set; }
    public Tournament Tournament { get; set; } = default!;
}
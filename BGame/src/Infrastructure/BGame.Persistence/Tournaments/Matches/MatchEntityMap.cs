using BGame.Entities.Tournaments.Matches;
using BGame.Entities.Tournaments.Matches.MatchStatuses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.Matches;

public class MatchEntityMap : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable("Matches");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.TeamOneId).IsRequired(false);
        builder.Property(x => x.TeamTwoId).IsRequired(false);
        builder.Property(x => x.Result).IsRequired(false);
        builder.Property(x => x.MatchStatus).HasDefaultValue(MatchStatus.Pending);
        builder.Property(x => x.ScoreTeamOne).IsRequired(false);
        builder.Property(x => x.ScoreTeamTwo).IsRequired(false);
        builder.Property(x => x.TeamOneSelectedResult).IsRequired(false);
        builder.Property(x => x.TeamTwoSelectedResult).IsRequired(false);
        builder.Property(x => x.IsTeamOneReady).HasDefaultValue(false);
        builder.Property(x => x.IsTeamTwoReady).HasDefaultValue(false);
        
        builder.HasOne(x => x.Tournament)
            .WithMany(x => x.Matches)
            .HasForeignKey(x => x.TournamentId);
    }
}
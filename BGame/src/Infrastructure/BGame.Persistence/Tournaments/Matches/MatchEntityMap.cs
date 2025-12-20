using BGame.Entities.Tournaments.Matches;
using BGame.Entities.Tournaments.Matches.MatchStatuses;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.Matches;

public class MatchEntityMap : IEntityTypeConfiguration<Match>
{
    public void Configure(EntityTypeBuilder<Match> builder)
    {
        builder.ToTable(name: "Matches");

        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.TeamOneId).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.TeamTwoId).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.Result).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.MatchStatus).HasDefaultValue(value: MatchStatus.Pending);
        builder.Property(propertyExpression: x => x.ScoreTeamOne).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.ScoreTeamTwo).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.TeamOneSelectedResult).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.TeamTwoSelectedResult).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.IsTeamOneReady).HasDefaultValue(value: false);
        builder.Property(propertyExpression: x => x.IsTeamTwoReady).HasDefaultValue(value: false);
        
        builder.HasOne(navigationExpression: x => x.Tournament)
            .WithMany(navigationExpression: x => x.Matches)
            .HasForeignKey(foreignKeyExpression: x => x.TournamentId);
    }
}
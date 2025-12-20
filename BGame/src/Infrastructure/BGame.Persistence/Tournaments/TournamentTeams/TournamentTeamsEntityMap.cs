using BGame.Entities.Tournaments.TournamentTeams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.TournamentTeams;

public class TournamentTeamsEntityMap : IEntityTypeConfiguration<TournamentTeam>
{
    public void Configure(EntityTypeBuilder<TournamentTeam> builder)
    {
        builder.ToTable(name: "TournamentTeams");
        
        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.Place).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.Title).IsRequired().HasMaxLength(maxLength: 100);
        builder.Property(propertyExpression: x => x.GamerId).IsRequired();

        builder.HasOne(navigationExpression: x => x.Tournament)
            .WithMany(navigationExpression: x => x.Teams)
            .HasForeignKey(foreignKeyExpression: x => x.TournamentId);
    }
}
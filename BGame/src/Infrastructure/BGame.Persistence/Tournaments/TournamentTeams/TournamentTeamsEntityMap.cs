using BGame.Entities.Tournaments.TournamentTeams;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments.TournamentTeams;

public class TournamentTeamsEntityMap : IEntityTypeConfiguration<TournamentTeam>
{
    public void Configure(EntityTypeBuilder<TournamentTeam> builder)
    {
        builder.ToTable("TournamentTeams");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Place).IsRequired(false);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(100);
        builder.Property(x => x.GamerId).IsRequired();

        builder.HasOne(x => x.Tournament)
            .WithMany(x => x.Teams)
            .HasForeignKey(x => x.TournamentId);
    }
}
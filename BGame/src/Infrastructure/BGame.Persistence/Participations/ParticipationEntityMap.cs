using BGame.Entities.Participations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Participations;

public class ParticipationEntityMap : IEntityTypeConfiguration<Participation>
{
    public void Configure(EntityTypeBuilder<Participation> builder)
    {
        builder.ToTable("Participations");
        builder.HasKey(x => new { x.GamerId, x.TournamentId });
        builder.Property(x => x.EarnedXp).IsRequired(false);
        builder.Property(x => x.IsCanceled).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.IsReady).HasDefaultValue(false).IsRequired();

        builder.HasOne(x => x.Gamer)
            .WithMany(g => g.Participations)
            .HasForeignKey(x => x.GamerId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(x => x.Tournament)
            .WithMany(g => g.Participations)
            .HasForeignKey(x => x.TournamentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
using BGame.Entities.Tournaments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Tournaments;

public class TournamentEntityMap : IEntityTypeConfiguration<Tournament>
{
    public void Configure(EntityTypeBuilder<Tournament> builder)
    {
        builder.ToTable("Tournaments");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.GameId).IsRequired();
        builder.Property(x => x.Capacity).IsRequired();
        builder.Property(x => x.Title).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Type).IsRequired();
        builder.Property(x => x.RewardXP).IsRequired();
        builder.Property(x => x.CreationXP).IsRequired();
        builder.Property(x => x.CreationDate).IsRequired();
        builder.Property(x => x.StartDateTime).IsRequired();
        builder.Property(x => x.EndDateTime).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        
        builder.HasOne(x => x.Gamenet)
            .WithMany(g => g.Tournaments)
            .HasForeignKey(x => x.GamnetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
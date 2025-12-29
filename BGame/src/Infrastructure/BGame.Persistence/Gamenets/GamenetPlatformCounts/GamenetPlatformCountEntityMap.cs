using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountEntityMap : IEntityTypeConfiguration<GamenetPlatformCount>
{
    public void Configure(EntityTypeBuilder<GamenetPlatformCount> builder)
    {
        builder.ToTable("GamenetPlatformCounts");
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_=>_.SlotCount).IsRequired();
        builder.Property(_=>_.GamenetId).IsRequired();
        builder.Property(_=>_.PlatformId).IsRequired();

        builder.HasOne(_ => _.Gamenet)
            .WithMany(_ => _.Platforms)
            .HasForeignKey(_ => _.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
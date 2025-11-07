using BGame.Entities.Gamers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers;

public class GamerPlatformEntityMap : IEntityTypeConfiguration<GamerPlatform>
{
    public void Configure(EntityTypeBuilder<GamerPlatform> builder)
    {
        builder.ToTable("GamerPlatforms");
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.GamerId).IsRequired();
        builder.Property(_ => _.PlatformId).IsRequired();

        builder.HasOne(_ => _.Gamer)
            .WithMany(_ => _.Platforms)
            .HasForeignKey(_ => _.GamerId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
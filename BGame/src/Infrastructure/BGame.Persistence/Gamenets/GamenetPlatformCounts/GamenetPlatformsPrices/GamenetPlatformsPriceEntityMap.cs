using BGame.Entities.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices;

public class GamenetPlatformsPriceEntityMap : IEntityTypeConfiguration<GamenetPlatformsPrice>
{
    public void Configure(EntityTypeBuilder<GamenetPlatformsPrice> builder)
    {
        builder.ToTable("GamenetPlatformsPrices");
        
        builder.HasKey(_ => _.Id);
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_=>_.Title).HasMaxLength(200).IsRequired();
        builder.Property(_=>_.Count).IsRequired();
        builder.Property(_=>_.PricePerHour).IsRequired();
        builder.Property(_=>_.IsVip).HasDefaultValue(false).IsRequired();
        builder.Property(_=>_.GamenetPlatformCountId).IsRequired();
        
        builder.HasOne(_ => _.GamenetPlatformCount)
            .WithMany(_ => _.PlatformsPrices)
            .HasForeignKey(_ => _.GamenetPlatformCountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
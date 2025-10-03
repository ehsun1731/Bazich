using BGame.Entities.Gamenets.Platforms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Platforms;

public class PlatformEntityMap : IEntityTypeConfiguration<PlatformCount>
{
    public void Configure(EntityTypeBuilder<PlatformCount> builder)
    {
        builder.ToTable(name: "Platforms");
        
        builder.HasKey(keyExpression: x => x.Id);
        
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd();
        builder.Property(propertyExpression: x => x.ComputerCount).HasDefaultValue(value: 0);
        builder.Property(propertyExpression: x => x.Ps5Count).HasDefaultValue(value: 0);
        builder.Property(propertyExpression: x => x.Ps4Count).HasDefaultValue(value: 0);
        builder.Property(propertyExpression: x => x.XboxCount).HasDefaultValue(value: 0);

        builder.HasOne(navigationExpression: x => x.Gamenet)
            .WithOne(navigationExpression: g => g.PlatformCount)
            .HasForeignKey<PlatformCount>(foreignKeyExpression: x => x.GamenetId);
    }
}
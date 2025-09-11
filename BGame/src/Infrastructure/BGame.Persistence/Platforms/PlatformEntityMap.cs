using BGame.Entities.Gamenets.Platforms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Platforms;

public class PlatformEntityMap : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.ToTable("Platforms");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ComputerCount).HasDefaultValue(0);
        builder.Property(x => x.Ps5Count).HasDefaultValue(0);
        builder.Property(x => x.Ps4Count).HasDefaultValue(0);
        builder.Property(x => x.XboxCount).HasDefaultValue(0);

        builder.HasOne(x => x.Gamenet)
            .WithOne(g => g.Platform)
            .HasForeignKey<Platform>(x => x.GamenetId);
    }
}
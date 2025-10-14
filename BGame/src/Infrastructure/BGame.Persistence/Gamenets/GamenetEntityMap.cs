using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetEntityMap : IEntityTypeConfiguration<Gamenet>
{
    public void Configure(EntityTypeBuilder<Gamenet> builder)
    {
        builder.ToTable(name: "Gamenets");
        builder.HasKey(x => x.Id);
        
        builder.Property(_ => _.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.UserId).HasMaxLength(255).IsRequired();
        builder.Property(_ => _.Name).HasMaxLength(150).IsRequired();
        builder.Property(_ => _.Licence).HasMaxLength(100).IsRequired();
        builder.Property(_ => _.NationalCode).HasMaxLength(15).IsRequired();
        builder.Property(_ => _.Xp).HasDefaultValue(0).IsRequired();
        builder.Property(_ => _.Rank).HasDefaultValue(0).IsRequired();
        builder.Property(_ => _.Description).HasMaxLength(2000).IsRequired(false);
        builder.Property(_ => _.LandLinePhone).HasMaxLength(50).IsRequired(false);
        builder.Property(_ => _.Avatar).HasMaxLength(255).IsRequired(false);
        builder.Property(_ => _.BigPoster).HasMaxLength(255).IsRequired(false);
        builder.Property(_ => _.IsValid).HasDefaultValue(false).IsRequired();
        builder.Property(_ => _.IsDeleted).HasDefaultValue(false).IsRequired();

        builder.OwnsOne(_ => _.Direction, direction =>
        {
            direction.Property(_ => _.Address)
                .HasColumnName("Direction_Address")
                .HasMaxLength(255)
                .IsRequired();
            direction.Property(_ => _.CityId)
                .HasColumnName("Direction_CityId")
                .IsRequired();
            direction.OwnsOne(_ => _.Coordinate, coordinate =>
            {
                coordinate.Property(_ => _.Latitude)
                    .HasColumnName("Coordinate_Latitude")
                    .IsRequired();
                coordinate.Property(_ => _.Longitude)
                    .HasColumnName("Coordinate_Longitude")
                    .IsRequired();
            });
        });

        builder.OwnsOne(_ => _.GamenetPlatformCount, platform =>
        {
            platform.Property(_ => _.Ps4Count)
                .HasColumnName("Platform_PS4Count")
                .HasDefaultValue(0)
                .IsRequired();
            platform.Property(_ => _.Ps5Count)
                .HasColumnName("Platform_PS5Count")
                .HasDefaultValue(0)
                .IsRequired();
            platform.Property(_ => _.XboxCount)
                .HasColumnName("Platform_XboxCount")
                .HasDefaultValue(0)
                .IsRequired();
            platform.Property(_ => _.ComputerCount)
                .HasColumnName("Platform_ComputerCount")
                .HasDefaultValue(0)
                .IsRequired();
        });
    }
}
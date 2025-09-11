using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetEntityMap : IEntityTypeConfiguration<Gamenet>
{
    public void Configure(EntityTypeBuilder<Gamenet> builder)
    {
        builder.ToTable("Gamenets");

        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
        builder.Property(x => x.NationalCode).IsRequired().HasMaxLength(15);
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Licence).IsRequired().HasMaxLength(100);
        builder.Property(x => x.XP).HasDefaultValue(0);
        builder.Property(x => x.Rank).HasDefaultValue(0);
        builder.Property(x => x.Address).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.LocationId).IsRequired();
        builder.Property(x => x.LandLinePhone).IsRequired(false).HasMaxLength(50);
        builder.Property(x => x.Avatar).IsRequired(false).HasMaxLength(255);
        builder.Property(x => x.BigPoster).IsRequired(false).HasMaxLength(255);
        builder.Property(x => x.Description).IsRequired(false).HasMaxLength(2000);
        builder.Property(x => x.IsValid).HasDefaultValue(false);
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
    }
}
using BGame.Entities.Gamers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers;

public class GamerEntityMap : IEntityTypeConfiguration<Gamer>
{
    public void Configure(EntityTypeBuilder<Gamer> builder)
    {
        builder.ToTable("Gamers");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CityId).IsRequired();
        builder.Property(x => x.UserId).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Gender).IsRequired();
        builder.Property(x => x.Avatar).IsRequired(false).HasMaxLength(255);
        builder.Property(x => x.Rank).HasDefaultValue(0);
        builder.Property(x => x.NickName).IsRequired().HasMaxLength(150);
        builder.Property(x => x.IsLocked).HasDefaultValue(false);
        builder.Property(x => x.Xp).HasDefaultValue(0);
        builder.Property(x => x.BirthDate).IsRequired();
        // builder.Property(x => x.GamePlatform).IsRequired(); //batman
        builder.Property(x => x.IsDeleted).HasDefaultValue(false);
    }
}
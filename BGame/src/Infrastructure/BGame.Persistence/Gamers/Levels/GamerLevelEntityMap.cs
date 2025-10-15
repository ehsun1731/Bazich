using BGame.Entities.Gamers.Levels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers.Levels;

public class GamerLevelEntityMap : IEntityTypeConfiguration<GamerLevel>
{
    public void Configure(EntityTypeBuilder<GamerLevel> builder)
    {
        builder.ToTable("GamerLevels");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(x => x.Level).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Media).HasMaxLength(255).IsRequired(false);
    }
}
using BGame.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games;

public class GameEntityMap : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Tile).IsRequired().HasMaxLength(100);
        builder.Property(b => b.Category).IsRequired().HasColumnType("NVARCHAR(MAX)");
        builder.Property(b => b.Platforms).IsRequired().HasColumnType("NVARCHAR(MAX)");
    }
}
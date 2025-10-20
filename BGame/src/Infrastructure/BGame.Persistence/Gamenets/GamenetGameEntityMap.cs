using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetGameEntityMap : IEntityTypeConfiguration<GamenetGame>
{
    public void Configure(EntityTypeBuilder<GamenetGame> builder)
    {
        builder.ToTable("GamenetGames");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.GameId).IsRequired();
        builder.Property(_ => _.GamenetId).IsRequired();
        
        builder.HasOne(x => x.Gamenet)
            .WithMany(x => x.Games)
            .HasForeignKey(x => x.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
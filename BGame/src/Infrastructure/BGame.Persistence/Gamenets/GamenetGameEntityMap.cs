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
        builder.HasKey(_ => new { _.GameId, _.GamenetId });
        builder.Property(_ => _.GameId).IsRequired();
        builder.Property(_ => _.GamenetId).IsRequired();
        
        builder.HasOne(x => x.Game)
            .WithMany(x => x.Gamenets)
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Gamenet)
            .WithMany(x => x.Games)
            .HasForeignKey(x => x.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
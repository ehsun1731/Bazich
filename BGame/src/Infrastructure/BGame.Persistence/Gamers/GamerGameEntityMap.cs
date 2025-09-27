using BGame.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers;

public class GamerGameEntityMap : IEntityTypeConfiguration<GamerGame>
{
    public void Configure(EntityTypeBuilder<GamerGame> builder)
    {
        builder.ToTable("GamerGames");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        // builder.HasOne(x => x.Game)
        //     .WithMany(x => x.GamerGames)
        //     .HasForeignKey(x => x.GameId); //batman
        
        builder.HasOne(x => x.Gamer)
            .WithMany(x => x.Games)
            .HasForeignKey(x => x.GamerId);
    }
}
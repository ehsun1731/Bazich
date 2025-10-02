using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetGameEntityMap : IEntityTypeConfiguration<GamenetGame>
{
    public void Configure(EntityTypeBuilder<GamenetGame> builder)
    {
        builder.ToTable("GamenetGames ");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        // builder.HasOne(x => x.Game)
        //     .WithMany(x => x.GamenetGames)
        //     .HasForeignKey(x => x.GameId);//batman
        
        builder.HasOne(x => x.Gamenet)
            .WithMany(x => x.Games)
            .HasForeignKey(x => x.GamenetId);
    }
}
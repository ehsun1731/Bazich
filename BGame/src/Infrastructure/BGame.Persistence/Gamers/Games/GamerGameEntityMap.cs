using BGame.Entities.Gamers.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamers.Games;

public class GamerGameEntityMap : IEntityTypeConfiguration<GamerGame>
{
    public void Configure(EntityTypeBuilder<GamerGame> builder)
    {
        builder.ToTable(name: "GamerGames");
        builder.HasKey(keyExpression: _ => new { _.GamerId, _.GameId });
        builder.Property(_ => _.GamerId).IsRequired();
        builder.Property(_ => _.GameId).IsRequired();

        builder.HasOne(navigationExpression: _ => _.Gamer)
            .WithMany(navigationExpression: _ => _.Games)
            .HasForeignKey(foreignKeyExpression: _ => _.GamerId)
            .OnDelete(deleteBehavior: DeleteBehavior.Cascade);

        builder.HasOne(navigationExpression: _ => _.Game)
            .WithMany(navigationExpression: _ => _.Gamers)
            .HasForeignKey(foreignKeyExpression: _ => _.GameId)
            .OnDelete(deleteBehavior: DeleteBehavior.Cascade);
    }
}
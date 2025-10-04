using BGame.Entities.Games.Platforms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games.Platforms;

public class GamePlatformEntityMap : IEntityTypeConfiguration<GamePlatform>
{
    public void Configure(EntityTypeBuilder<GamePlatform> builder)
    {
        builder.HasKey(keyExpression: _ => new { _.GameId, _.PlatformId });

        builder.HasOne(navigationExpression: _ => _.Game).WithMany(navigationExpression: _ => _.Platforms)
            .HasForeignKey(foreignKeyExpression: _ => _.GameId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);

        builder.HasOne(navigationExpression: _ => _.Platform).WithMany(navigationExpression: _ => _.Games)
            .HasForeignKey(foreignKeyExpression: _ => _.PlatformId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);
    }
}
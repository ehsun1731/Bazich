using BGame.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games;

public class GamePlatformEntityMap : IEntityTypeConfiguration<GamePlatform>
{
    public void Configure(EntityTypeBuilder<GamePlatform> builder)
    {
        builder.HasKey(_ => new { _.GameId, _.PlatformId });

        builder.HasOne(_ => _.Game).WithMany(_ => _.Platforms)
            .HasForeignKey(_ => _.GameId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(_ => _.Platform).WithMany(_ => _.Games)
            .HasForeignKey(_ => _.PlatformId).OnDelete(DeleteBehavior.Cascade);
    }
}
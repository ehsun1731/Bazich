using BGame.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games;

public class GameCategoryEntityMap : IEntityTypeConfiguration<GameCategory>
{
    public void Configure(EntityTypeBuilder<GameCategory> builder)
    {
        builder.ToTable("GameCategories");
        builder.HasKey(_ => new { _.GameId, _.CategoryId });

        builder.HasOne(_ => _.Game).WithMany(_ => _.Categories)
            .HasForeignKey(_ => _.GameId).OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(_ => _.Category).WithMany(_ => _.Games)
            .HasForeignKey(_ => _.CategoryId).OnDelete(DeleteBehavior.Cascade);
    }
}
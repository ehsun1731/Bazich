using BGame.Entities.Games.Categories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games.Categories;

public class GameCategoryEntityMap : IEntityTypeConfiguration<GameCategory>
{
    public void Configure(EntityTypeBuilder<GameCategory> builder)
    {
        builder.ToTable(name: "GameCategories");
        builder.HasKey(keyExpression: _ => new { _.GameId, _.CategoryId });

        builder.HasOne(navigationExpression: _ => _.Game).WithMany(navigationExpression: _ => _.Categories)
            .HasForeignKey(foreignKeyExpression: _ => _.GameId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);

        builder.HasOne(navigationExpression: _ => _.Category).WithMany(navigationExpression: _ => _.Games)
            .HasForeignKey(foreignKeyExpression: _ => _.CategoryId).OnDelete(deleteBehavior: DeleteBehavior.Cascade);
    }
}
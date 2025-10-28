using BGame.Entities.Games;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games;

public class GameEntityMap : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable(name: "Games");
        builder.HasKey(keyExpression: x => x.Id);
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.Title).HasMaxLength(maxLength: 100).IsRequired();
        builder.Property(propertyExpression: x => x.Description).HasMaxLength(maxLength: 250).IsRequired(required: false);
        builder.Property(propertyExpression: x => x.Media).HasMaxLength(maxLength: 36).IsRequired();
    }
}
using BGame.Entities.Games.Platforms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games.Platforms;

public class PlatformEntityMap : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.ToTable(name: "Platforms");
        builder.HasKey(keyExpression: x => x.Id);
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: _ => _.Title).HasMaxLength(maxLength: 100).IsRequired();
        builder.Property(propertyExpression: _ => _.Description).HasMaxLength(maxLength: 250).IsRequired(required: false);
        builder.Property(propertyExpression: _ => _.Media).HasMaxLength(maxLength: 36).IsRequired();
        builder.Property(propertyExpression: _ => _.ForGamer).IsRequired();
        builder.Property(propertyExpression: _ => _.ForGamenet).IsRequired();
    }
}
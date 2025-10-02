using BGame.Entities.Games.Platforms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Games.Platforms;

public class PlatformEntityMap : IEntityTypeConfiguration<Platform>
{
    public void Configure(EntityTypeBuilder<Platform> builder)
    {
        builder.ToTable("Platforms");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(_ => _.Title).HasMaxLength(100).IsRequired();
        builder.Property(_ => _.Description).HasMaxLength(250).IsRequired(false);
        builder.Property(_ => _.Media).HasMaxLength(36).IsRequired();
        builder.Property(_ => _.ForGamer).IsRequired();
        builder.Property(_ => _.ForGamenet).IsRequired();
    }
}
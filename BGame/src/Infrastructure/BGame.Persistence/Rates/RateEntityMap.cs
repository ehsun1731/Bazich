using BGame.Entities.Rates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Rates;

public class RateEntityMap : IEntityTypeConfiguration<Rate>
{
    public void Configure(EntityTypeBuilder<Rate> builder)
    {
        builder.ToTable("Rates");

        builder.HasKey(x => new { x.GamenetId, x.GamerId });
        builder.Property(x => x.Value).IsRequired().HasColumnType("decimal(3,1)");
    }
}
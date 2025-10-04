using BGame.Entities.Rates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Rates;

public class RateEntityMap : IEntityTypeConfiguration<Rate>
{
    public void Configure(EntityTypeBuilder<Rate> builder)
    {
        builder.ToTable(name: "Rates");

        builder.HasKey(keyExpression: x => new { x.GamenetId, x.GamerId });
        builder.Property(propertyExpression: x => x.Value).IsRequired().HasColumnType(typeName: "decimal(3,1)");
    }
}
using BGame.Entities.Locations.Provinces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Locations.Provinces;

public class ProvinceEntityMap : IEntityTypeConfiguration<Province>
{
    public void Configure(EntityTypeBuilder<Province> builder)
    {
        builder.ToTable(name: "Provinces");
        
        builder.HasKey(keyExpression: x => x.Id);
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.Name).IsRequired().HasMaxLength(maxLength: 168);
    }
}
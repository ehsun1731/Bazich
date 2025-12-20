using BGame.Entities.Locations.Cities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Locations.Cities;

public class CityEntityMap : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable(name: "Cities");

        builder.HasKey(keyExpression: x => x.Id);
        builder.Property(propertyExpression: x => x.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(propertyExpression: x => x.Name).IsRequired().HasMaxLength(maxLength: 168);

        builder.OwnsOne(navigationExpression: _ => _.CenterCoordinate, buildAction: coordinate =>
        {
            coordinate.Property(propertyExpression: _ => _.Latitude)
                .HasColumnName(name: "CenterCoordinate_Latitude")
                .IsRequired();
            coordinate.Property(propertyExpression: _ => _.Longitude)
                .HasColumnName(name: "CenterCoordinate_Longitude")
                .IsRequired();
        });

        builder.HasOne(navigationExpression: x => x.Province)
            .WithMany(navigationExpression: p => p.Cities)
            .HasForeignKey(foreignKeyExpression: x => x.ProvinceId)
            .OnDelete(deleteBehavior: DeleteBehavior.Cascade);
    }
}
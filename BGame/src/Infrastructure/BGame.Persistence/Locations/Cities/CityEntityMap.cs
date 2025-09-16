using BGame.Entities.Locations.Cities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Locations.Cities;

public class CityEntityMap : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Name).IsRequired().HasMaxLength(168);

        builder.OwnsOne(_ => _.CenterCoordinate, coordinate =>
        {
            coordinate.Property(_ => _.Latitude)
                .HasColumnName("Latitude")
                .IsRequired();
            coordinate.Property(_ => _.Longitude)
                .HasColumnName("Longitude")
                .IsRequired();
        });

        builder.HasOne(x => x.Province)
            .WithMany(p => p.Cities)
            .HasForeignKey(x => x.ProvinceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
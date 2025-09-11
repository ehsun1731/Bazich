using BGame.Entities.Locations;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Location = BGame.Entities.Locations.Location;

namespace BGame.Persistence.Locations;

public class LocationEntityMap : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("Locations");
        
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.HasOne(x => x.City)
            .WithMany(x => x.Locations)
            .HasForeignKey(x => x.CityId);
    }
}
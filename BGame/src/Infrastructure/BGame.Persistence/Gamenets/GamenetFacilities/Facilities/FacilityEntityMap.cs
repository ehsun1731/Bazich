using BGame.Entities.Gamenets.GamenetFacilities.Facilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetFacilities.Facilities;

public class FacilityEntityMap : IEntityTypeConfiguration<Facility>
{
    public void Configure(EntityTypeBuilder<Facility> builder)
    {
        builder.ToTable(name: "Facilities");
        
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property( f => f.Title).IsRequired().HasMaxLength(200);
    }
}
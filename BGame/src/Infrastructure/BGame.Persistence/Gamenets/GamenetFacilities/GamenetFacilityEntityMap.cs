using BGame.Entities.Gamenets.GamenetFacilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetFacilities;

public class
    GamenetFacilityEntityMap : IEntityTypeConfiguration<GamenetFacility>
{
    public void Configure(EntityTypeBuilder<GamenetFacility> builder)
    {
        builder.ToTable(name: "GamenetFacilities");

        builder.HasKey(gf => gf.Id);
        builder.Property(gf => gf.Id).ValueGeneratedOnAdd().IsRequired();
        builder.Property(gf => gf.FacilityId).IsRequired();
        builder.Property(gf => gf.GamenetId).IsRequired();

        builder.HasOne(_ => _.Gamenet)
            .WithMany(_ => _.Facilities)
            .HasForeignKey(_ => _.GamenetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
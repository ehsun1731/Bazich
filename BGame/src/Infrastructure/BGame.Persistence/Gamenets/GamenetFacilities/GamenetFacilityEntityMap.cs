using BGame.Entities.Gamenets.GamenetFacilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets.GamenetFacilities;

public class GamenetFacilityEntityMap : IEntityTypeConfiguration<GamenetFacility>
{
    public void Configure(EntityTypeBuilder<GamenetFacility> builder)
    {
        
    }
}
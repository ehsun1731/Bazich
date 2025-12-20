using BGame.Entities.Gamenets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BGame.Persistence.Gamenets;

public class GamenetPlatformsPriceEntityMap : IEntityTypeConfiguration<GamenetPlatformsPrice>
{
    public void Configure(EntityTypeBuilder<GamenetPlatformsPrice> builder)
    {
        
    }
}
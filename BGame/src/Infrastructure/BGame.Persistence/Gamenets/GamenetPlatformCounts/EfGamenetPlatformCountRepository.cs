using BGame.Persistence.DataContext;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;

namespace BGame.Persistence.Gamenets.GamenetPlatformCounts;

public class EfGamenetPlatformCountRepository(EfDataContext context) : GamenetPlatformCountRepository
{
    
}
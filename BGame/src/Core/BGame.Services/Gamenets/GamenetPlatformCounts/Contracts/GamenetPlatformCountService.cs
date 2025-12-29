using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;

public interface GamenetPlatformCountService : IService
{
    Task Update(UpdateGamenetPlatformsSlotCountsDto dto, long gamenetId);
}
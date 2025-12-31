using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;

public interface GamenetPlatformsPriceService : IService
{
    Task Add(AddGamenetPlatformsPriceDto dto, long gamenetId);
    Task Delete(long platformPriceId);
    Task Update(UpdateGamenetPlatformPriceDto dto,long gamenetId,long id);
}
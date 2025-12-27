using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

public interface GamenetPlatformsPriceService : IService
{
    Task Add(AddGamenetPlatformsPriceDto dto, long gamenetId);
}
using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;

public interface GetPlatformsPriceQuery : IQuery
{
    Task<List<GetPlatformsPriceQueryDto>> Execute(long gamenetId);
}
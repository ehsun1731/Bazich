using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.Queries;

public interface GetGamenetPlatformPriceQuery : IQuery
{
    Task<GetGamenetPlatformPriceQueryDto?> Execute(long id);
}
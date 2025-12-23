using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;

public interface GetPlatformsPriceQuery : IQuery
{
    Task<List<GetPlatformsPriceQueryDto>> Execute(string gamenetUserId);
}
using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.Queries;

namespace BGame.Services.Gamenets.Contracts.Queries;

public interface GetPlatformsPriceQuery : IQuery
{
    Task<List<GetPlatformsPriceQueryDto>> Execute(string gamenetUserId);
}
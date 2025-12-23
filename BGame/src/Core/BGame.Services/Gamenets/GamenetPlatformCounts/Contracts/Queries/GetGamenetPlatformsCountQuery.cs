using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;

public interface GetGamenetPlatformsCountQuery : IQuery
{
    Task<List <GetGamenetPlatformsCountQueryDto>> Execute(string gamenetUserId);
}
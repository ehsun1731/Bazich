using BGame.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.Queries;

public interface GetRemainingGamenetPlatformCountsQuery : IQuery
{
    Task<List<GetRemainingGamenetPlatformCountsQueryDto>> Execute(long gamenetId);
}
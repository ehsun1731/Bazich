using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;

namespace BGame.Services.Games.Platforms.Contracts.Queries;

public interface GetGamerPlatformsQuery : IQuery
{
    Task<List<GetGamerPlatformsQueryDto>> Execute();
}
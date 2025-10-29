using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Platforms.Contracts.DTOs.Query;

namespace BGame.Services.Games.Platforms.Contracts.Queries;

public interface GetGamenetPlatformsQuery : IQuery
{
    Task<List<GetGameNetPlatformsQueryDto>> Execute();
}
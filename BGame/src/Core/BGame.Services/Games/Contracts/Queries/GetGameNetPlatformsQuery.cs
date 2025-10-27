using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;

namespace BGame.Services.Games.Contracts.Queries;

public interface GetGameNetPlatformsQuery : IQuery
{
    Task<List<GetGameNetPlatformsDto>> Execute();
}
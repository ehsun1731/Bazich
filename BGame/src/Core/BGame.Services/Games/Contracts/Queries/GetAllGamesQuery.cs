using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;

namespace BGame.Services.Games.Contracts.Queries;

public interface GetAllGamesQuery : IQuery

{
    Task<List<GetAllGamesQueryDto>> Execute();
}
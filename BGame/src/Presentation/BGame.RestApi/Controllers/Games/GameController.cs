using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Games;

public class GameController(
    GetAllGamesQuery
        getAllGamesQuery) 
    : BaseApiController
{
    [HttpGet]
    public async Task<List<GetAllGamesQueryDto>> GetAllGames()
    {
        return await getAllGamesQuery.Execute();
    }
}
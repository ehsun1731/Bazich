using BGame.RestApi.Config.Api;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Request;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Games;

public class GameController(
    GetAllGamesQuery
        getAllGamesQuery,
    GameService
        service) 
    : BaseApiController
{
    [HttpGet]
    public async Task<List<GetAllGamesQueryDto>> GetAllGames()
    {
        return await getAllGamesQuery.Execute();
    }
[AllowAnonymous]
    [HttpPost]
    public async Task Add(AddGameDto dto)
    {
        await service.Add(dto);
    }
}
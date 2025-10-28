using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using BGame.Services.Games.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BGame.RestApi.Controllers.Games;

public class GameController(
    GetGamerPlatformsQuery
        getGamerPlatformsQuery,
    GetAllGamesQuery
        getAllGamesQuery,
    GetGameNetPlatformsQuery
        getGameNetPlatformsQuery) 
    : BaseApiController
{
    [HttpGet("gamer-platforms")]
    public async Task<List<GetGamerPlatformsDto>> GetGamerPlatforms()
    {
        return await getGamerPlatformsQuery.Execute();
    }

    [HttpGet("gamenet-platforms")]
    public async Task<List<GetGameNetPlatformsDto>> GetGamenetPlatforms()
    {
        return await getGameNetPlatformsQuery.Execute();
    }

    [HttpGet("gamer")]
    public async Task<List<GetAllGamesDto>> GetAllGames()
    {
        return await getAllGamesQuery.Execute();
    }
}
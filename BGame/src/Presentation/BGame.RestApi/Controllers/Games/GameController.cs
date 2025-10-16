using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BGame.RestApi.Controllers.Games;

public class GameController(GameQuery gameQuery)  : BaseApiController
{
    [HttpGet("gamer-platforms")]
    public async Task<List<GetGamerPlatformsDto>> GetGamerPlatforms()
    {
        return await gameQuery.GetGamerPlatforms();
    }
    [HttpGet("gamenet-platforms")]
    public async Task<List<GetGameNetPlatformsDto>> GetGamenetPlatforms()
    {
        return await gameQuery.GetGameNetPlatforms();
    }

    [HttpGet("gamer")]
    public async Task<List<GetAllGamesDto>> GetAllGames()
    {
        return await gameQuery.GetAllGames();
    }
}
using BGame.RestApi.Config.BaseAPI;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamers;

public class GamerController(GetGamerInfoQuery getGamerInfoQuery ) 
    : BaseApiController
{
    [HttpGet]
    public async Task<GetGamerInfoDto?> GetGamerInfoQuery(string gamerId)
    {
       return await getGamerInfoQuery.Execute(gamerId);
    }
}
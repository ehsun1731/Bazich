using BGame.Entities.Gamers;
using BGame.Entities.Games;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Exceptions;
using BGame.Services.Tools.StringsAndIntegers.Randomgenerator;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamers;

public class GamerAppService(
    UnitOfWork unitOfWork,
    GamerRepository repository,
    GameRepository gameRepository) : GamerService
{
    public async Task Add(AddGamerDto dto)
    {
        var distinctGameIds = dto.GameIds.Distinct().ToList();
        await StopIfSomeGamesNotFound(distinctGameIds);
        var inviteCode = "@" + RandomGenerator.Alphanumeric(10)
                             + "/" + dto.BirthDate.Month;
        var gamer = new Gamer
        {
            UserId = dto.UserId,
            NickName = dto.NickName,
            // GamePlatform = dto.GamePlatform, //batman
            CityId = dto.CityId,
            Gender = dto.Gender,
            Avatar = dto.Avatar,
            BirthDate = dto.BirthDate,
            InviteCode = inviteCode,
            Games = distinctGameIds.Select(gameId => new GamerGame
                {
                    GameId = gameId,
                }
            ).ToList()
        };
        
        //batman Add gamer
    }

    private async Task StopIfSomeGamesNotFound(List<int> gameIds)
        => _ = await gameRepository.DoAllIdsExists(gameIds)
            ? throw new SomeGamesNotFoundException()
            : true;
    
    

}
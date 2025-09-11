using BGame.Entities.Gamers;
using BGame.Entities.Games;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamers;

public class GamerAppService(
    IUnitOfWork unitOfWork,
    IGameRepository gameRepository) : IGamerService
{
    public async Task Add(AddGamerDto dto)
    {
        var gamer = new Gamer
        {
            UserId = dto.UserId,
            NickName = dto.NickName,
            GamePlatform = dto.GamePlatform,
            LocationId = dto.LocationId,
            Gender = dto.Gender,
            Avatar = dto.Avatar,
            BirthDateTime = dto.BirthDate
        };

        await AddGames(gamer, dto.GameIds);
    }

    private async Task AddGames(Gamer gamer, List<int> dtoGameIds)
    {
        foreach (var gameId in dtoGameIds)
        {
            if (! await gameRepository.DoesExistById(gameId))
            {
                throw new AnyOfGamesNotFoundException();
            }
            gamer.Games.Add(new GamerGame
            {
                GameId = gameId
            });
        }
    }
    
}
using BGame.Entities.Gamers;
using BGame.Entities.Games;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Gamers.Exceptions;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Exceptions;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.Locations.Cities.Contracts;
using BGame.Services.Locations.Cities.Exceptions;
using BGame.Services.Tools.StringsAndIntegers.RandomGenerator;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;

namespace BGame.Services.Gamers;

public class GamerAppService(
    UnitOfWork unitOfWork,
    GamerRepository repository,
    GameRepository gameRepository,
    UserRepository userRepository,
    PlatformRepository platformRepository,
    CityRepository cityRepository)
    : GamerService
{
    public async Task Add(AddGamerDto dto)
    {
        await StopIfUserIdNotFound(dto.UserId);
        await StopIfPlatformIdNotFound(dto.PlatformId);
        await StopIfCityIdNotFound(dto.CityId);
        var distinctGameIds = dto.GameIds.Distinct().ToList();
        await StopIfSomeGamesNotFound(distinctGameIds);
        var inviteCode =
            RandomStringGenerator.InviteCode(dto.BirthDate.Month.ToString());
        var gamer = new Gamer
        {
            IsActive = true,
            UserId = dto.UserId,
            NickName = dto.NickName,
            CityId = dto.CityId,
            Gender = dto.Gender,
            Avatar = dto.Avatar,
            BirthDate = dto.BirthDate,
            InviteCode = inviteCode,
            Platforms = new List<GamerPlatform>()
            {
                new GamerPlatform()
                {
                    PlatformId = dto.PlatformId
                }
            },
            Games = distinctGameIds.Select(gameId => new GamerGame
                {
                    GameId = gameId,
                }
            ).ToList()
        };

        repository.Add(gamer);
        await unitOfWork.Save();
    }

    public async Task Update(
        UpdateGamerDto dto,
        string userId)
    {
       
        var gamer = await repository.FindByUserId(userId);

        await StopIfGamerNotFound(gamer.Id);
        await StopIfCityIdNotFound(dto.CityId);
        await StopIfPlatformIdNotFound(dto.PlatformId);

        gamer.Avatar = dto.Avatar;
        gamer.NickName = dto.NicKName;
        gamer.CityId = dto.CityId;
        gamer.Platforms.Clear();
        gamer.Platforms.Add(new GamerPlatform
        {
            PlatformId = dto.PlatformId,
            GamerId = gamer.Id
        });
        await unitOfWork.Save();
    }

    private async Task StopIfCityIdNotFound(int cityId)
        => _ = !await cityRepository.ExistsById(cityId)
            ? throw new CityNotFoundException()
            : true;

    private async Task StopIfPlatformIdNotFound(int platformId)
        => _ = !await platformRepository.ExistsById(platformId)
            ? throw new PlatformNotFoundException()
            : true;

    private async Task StopIfUserIdNotFound(string userId)
        => _ = !await userRepository.ExistsById(userId)
            ? throw new UserNotFoundException()
            : true;

    private async Task StopIfSomeGamesNotFound(List<int> gameIds)
        => _ = !await gameRepository.DoAllIdsExists(gameIds)
            ? throw new SomeGamesNotFoundException()
            : true;

    private async Task StopIfGamerNotFound(long gamerId)
        => _ = !await repository.ExistsById(gamerId)
            ? throw new GamerNotFoundException()
            : true;
}
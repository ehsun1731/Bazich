using BGame.Entities.Gamers;
using BGame.Entities.Games;
using BGame.Services.Common.Tools.StringsAndIntegers.RandomGenerator;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Gamers.Exceptions;
using BGame.Services.Games.Contracts;
using BGame.Services.Games.Exceptions;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.Locations.Cities.Contracts;
using BGame.Services.Locations.Cities.Exceptions;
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
        string userId,
        UpdateGamerDto dto)
    {
        var gamer = await repository.FindByUserIdWithPlatforms(userId);
        StopIfGamerNotFound(gamer);
        await StopIfCityIdNotFound(dto.CityId);
        await StopIfPlatformIdNotFound(dto.PlatformId);

        var isUpdated = false;
        isUpdated |= UpdateExtensions.SetIfChanged(gamer!.NickName,
            dto.NicKName, v => gamer.NickName = v);
        isUpdated |= UpdateExtensions.SetIfChanged(gamer.CityId, dto.CityId,
            v => gamer.CityId = v);

        var platformIds = new List<int> { dto.PlatformId };

        isUpdated |= gamer.Platforms.SyncByKey(
            platformIds,
            p => p.PlatformId,
            id => new GamerPlatform
            {
                PlatformId = id,
                GamerId = gamer.Id
            }
        );

        if (isUpdated)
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
        => _ = !await userRepository.IdExists(userId)
            ? throw new UserNotFoundException()
            : true;

    private async Task StopIfSomeGamesNotFound(List<int> gameIds)
        => _ = !await gameRepository.DoAllIdsExists(gameIds)
            ? throw new SomeGamesNotFoundException()
            : true;

    private void StopIfGamerNotFound(Gamer? gamer)
        => _ = gamer is null
            ? throw new GamerNotFoundException()
            : true;

}
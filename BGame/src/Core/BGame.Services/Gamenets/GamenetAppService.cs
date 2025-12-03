using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;
using BGame.Services.Common.Tools.StringsAndIntegers.StringValidator;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.Locations.Cities.Contracts;
using BGame.Services.Locations.Cities.Exceptions;

namespace BGame.Services.Gamenets;

public class GamenetAppService(
    UnitOfWork unitOfWork,
    GamenetRepository repository,
    UserRepository userRepository,
    CityRepository cityRepository,
    PlatformRepository platformRepository)
    : GamenetService
{
    public async Task Add(AddGamenetDto dto)
    {
        await StopIfUserIdNotFound(dto.UserId);
        StopIfLicenceIsNotValid(dto.Licence);
        StopIfLandLinePhoneIsNotValid(dto.LandLinePhone);
        await StopIfLicenceIsAlreadyExists(dto.Licence);

        var gamenet = new Gamenet
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Licence = dto.Licence,
            LandLinePhone = dto.LandLinePhone,
        };

        repository.Add(gamenet);
        await unitOfWork.Save();
    }

    public async Task CompleteProfile(string userId, CompleteGamenetProfileDto dto)
    {
        var gamenet = await repository.FindByUserIdWithPlatforms(userId);
        StopIfGamenetNotFound(gamenet);
        await StopIfCityIdNotFound(dto.CityId);
        
        var platformIds = dto.PlatformsCount.Select(_=>_.PlatformId).Distinct().ToList();
        await StopIfSomePlatformIdsNotFound(platformIds);
        var platformCount = dto.PlatformsCount.Distinct().ToList();
        

        gamenet!.Direction.Address = dto.Address;
        gamenet.Direction.CityId = dto.CityId;
        gamenet.Direction.Coordinate.Latitude = dto.Coordinate.Lat;
        gamenet.Direction.Coordinate.Longitude = dto.Coordinate.Long;
        gamenet.Platforms = platformCount
            .Select(p => new GamenetPlatformCount
            {
                Gamenet = gamenet,
                GamenetId = gamenet.Id,
                PlatformId = p.PlatformId,
                SlotCount = p.Count
            })
            .ToHashSet();

        await unitOfWork.Save();
    }

    private async Task StopIfSomePlatformIdsNotFound(List<int> platformIds)
        => _ = !await platformRepository.AllIdsExists(platformIds)
            ? throw new SomePlatformsNotFoundException()
            : true;

    private async Task StopIfCityIdNotFound(int cityId)
        => _ = !await cityRepository.ExistsById(cityId)
            ? throw new CityNotFoundException()
            : true;
    

    private void StopIfGamenetNotFound(Gamenet? gamenet)
        => _ = gamenet ??
               throw new GamenetNotFoundException();
    

    private void StopIfLandLinePhoneIsNotValid(string LandLinePhone)
        => _ = !LandLinePhone.IsValidIrPhoneNumber()
            ? throw new InvalidLandLinePhoneException()
            : true;

    private  void StopIfLicenceIsNotValid(string licence)                                                   
        => _ = !licence.IsOnlyDigits()
            ? throw new InvalidLicenceException()
            : true;

    private async Task StopIfUserIdNotFound(string userId)
        => _ = !await userRepository.IdExists(userId)
            ? throw new UserNotFoundException()
            : true;
    
    private async Task StopIfLicenceIsAlreadyExists(string licence)
        => _ = await repository.LicenceExists(licence)
            ? throw new LicenceIsAlreadyExistsException()
            : true;
}
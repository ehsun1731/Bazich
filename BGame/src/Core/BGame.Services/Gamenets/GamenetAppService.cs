using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;
using BGame.Services.Common.Tools.StringsAndIntegers.StringValidator;
using BGame.Services.Common.Tools.UpdateExtentions;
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
    public async Task<long> Add(AddGamenetDto dto)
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
        return gamenet.Id;
    }

    public async Task CompleteProfile(string userId, CompleteGamenetProfileDto dto)
    {
        StopIfAnyPlatformCountHasConflictingWithAnother(
            dto.PlatformsCount.Select(_ => _.PlatformId).ToList());
        StopIfCoordinateIsNotValid(dto.Coordinate.Lat, dto.Coordinate.Long);
        var gamenet = await repository.FindByUserId(userId);
        StopIfGamenetNotFound(gamenet);
        await StopIfCityIdNotFound(dto.CityId);
        await StopIfSomePlatformIdsNotFound(dto.PlatformsCount.Select(_=>_.PlatformId).ToList());
        
        gamenet!.Direction.Address = dto.Address;
        gamenet.Direction.CityId = dto.CityId;
        gamenet.Direction.Coordinate.Latitude = dto.Coordinate.Lat;
        gamenet.Direction.Coordinate.Longitude = dto.Coordinate.Long;
        gamenet.Platforms = dto.PlatformsCount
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

    public async Task UpdateDirection(UpdateDirectionDto dto, long gamenetId)
    {
        await StopIfGamenetNotFound(gamenetId);
        await StopIfCityIdNotFound(dto.CityId);
        var gamenet = await repository.FindById(gamenetId);
        var direction = gamenet!.Direction;

        var isUpdated = false;
        isUpdated |= UpdateExtensions.SetIfChanged(direction.Address,
            dto.Address, v => direction.Address = v);
        isUpdated |= UpdateExtensions.SetIfChanged(direction.CityId,
            dto.CityId, v => direction.CityId = v);
        isUpdated |= UpdateExtensions.SetIfChanged(direction.Coordinate.Latitude,
            dto.Coordinate.Lat, v => direction.Coordinate.Latitude = v);
        isUpdated |= UpdateExtensions.SetIfChanged(direction.Coordinate.Longitude,
            dto.Coordinate.Long, v => direction.Coordinate.Longitude = v);

        if (isUpdated)
            await unitOfWork.Save();
    }
    private async Task StopIfGamenetNotFound(long gamenetId)
        => _ = !await repository.IdExists(gamenetId)
            ? throw new GamenetNotFoundException()
            : true;

    private void StopIfCoordinateIsNotValid(double lat, double lng)
        => _ = lat is < -90 or > 90
            ? throw new InvalidCoordinateException()
            : lng is < -180 or > 180
                ? throw new InvalidCoordinateException()
                : true;

    private void StopIfAnyPlatformCountHasConflictingWithAnother(
        List<int> platformIds)
        => _ = platformIds.Distinct().Count() != platformIds.Count()
            ? throw new PlatformCountHasConflictingException()
            : true;
    

    private async Task StopIfSomePlatformIdsNotFound(List<int> platformIds)
        => _ = !await platformRepository.AllIdsForGamenetExists(platformIds)
            ? throw new SomePlatformsNotFoundException()
            : true;

    private async Task StopIfCityIdNotFound(int? cityId)
        => _ = !await cityRepository.ExistsById(cityId)
            ? throw new CityNotFoundException()
            : true;


    private void StopIfGamenetNotFound(Gamenet? gamenet)
        => _ = gamenet is null
            ? throw new GamenetNotFoundException()
            : true;
    

    private void StopIfLandLinePhoneIsNotValid(string landLinePhone)
        => _ = !landLinePhone.IsValidIrPhoneNumber()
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
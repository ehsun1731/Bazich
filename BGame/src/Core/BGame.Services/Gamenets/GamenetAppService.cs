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

namespace BGame.Services.Gamenets;

public class GamenetAppService(
    UnitOfWork unitOfWork,
    GamenetRepository repository,
    UserRepository userRepository)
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

    private void StopIfLandLinePhoneIsNotValid(string LandLinePhone)
        => _ = !LandLinePhone.IsValidIrPhoneNumber()
            ? throw new LandLinePhoneIsNotValidException()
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
        => _ = await repository.DoesLicenceExist(licence)
            ? throw new LicenceIsAlreadyExistsException()
            : true;
}
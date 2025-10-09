using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.AddGamenet;

public class AddGamenetCommandHandler (
    UserService userService,
    UnitOfWork unitOfWork,
    GamenetService gamenetService,
    IIdentityService identityService) : AddGamenetHandler
{
    public async Task<BaseUserInformationDto> Handle(AddGamenetHandlerCommand cmd)
    {
        
        await unitOfWork.Begin();

        try
        {
            var hashedPassword = identityService.HashPassword(cmd.Password);
            var userDto = new AddUserDto
            {
                Username = cmd.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.PhoneNumber,
                FirstName = cmd.FirstName,
                LastName = cmd.LastName,
                Email = cmd.Email
            };
            var userId = await userService.Add(userDto);

            var gamenetDto = new AddGamenetDto
            {
                UserId = userId,
                Name = cmd.Name,
                National = cmd.NationalCode,
                Licence = cmd.Licence,
                Address = cmd.Address,
                LandLinePhone = cmd.LandLinePhone,
                CityId = cmd.CityId,
                Location = new LocationDto()
                {
                    Lat = cmd.Location.Lat,
                    Long = cmd.Location.Long
                },
                PlatformCount = new PlatformCountDto()
                {
                    Ps4Count = cmd.PlatformCountCommand.Ps4Count,
                    Ps5Count = cmd.PlatformCountCommand.Ps5Count,
                    XBoxCount = cmd.PlatformCountCommand.XBoxCount,
                    PcCount = cmd.PlatformCountCommand.PcCount
                },
            };
            await gamenetService.Add(gamenetDto);
            
            var response = await userService.AddGamenetRole(userId);
            await unitOfWork.Commit();
            return response;

        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Application.Gamers.AddGamer;

public class AddGamerCommandHandler(
    UserService userService,
    UnitOfWork unitOfWork,
    GamerService gamerService,
    IIdentityService identityService) : AddGamerHandler
{
    public async Task<BaseUserInformationDto> Handle(AddGamerHandlerCommand cmd)
    {

        await unitOfWork.Begin();

        try
        {
            var hashedPassword = identityService.HashPassword(cmd.Password);
            var userId = await userService.Add(new AddUserDto
            {
                Username = cmd.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.PhoneNumber,
                FirstName = cmd.FirstName,
                LastName = cmd.LastName,
                Email = cmd.Email
            });
            await gamerService.Add(new AddGamerDto
            {
                NickName = cmd.NickName,
                UserId = userId,
                UserName = cmd.Username,
                CityId = cmd.CityId,
                BirthDate = cmd.BirthDate,
                // GamePlatform = cmd.GamePlatform, //batman
                Gender = cmd.Gender,
                GameIds = cmd.GameIds
            });
            var response = await userService.AddGamerRole(userId);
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
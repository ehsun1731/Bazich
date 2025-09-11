using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.DTOs;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Request;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Application.Gamers.AddGamer;

public class AddGamerCommandHandler(
    IUserService userService,
    IUnitOfWork unitOfWork,
    IGamerService gamerService) : IAddGamerHandler
{
    public async Task<BaseUserInformationDto> Handle(AddGamerHandlerCommand cmd)
    {

        await unitOfWork.Begin();

        try
        {
            var userId = await userService.Add(new AddUserDto
            {
                Username = cmd.Username,
                Password = cmd.Password,
                PhoneNumber = cmd.PhoneNumber,
                FirstName = cmd.FirstName,
                LastName = cmd.LastName,
                Email = cmd.Email
            });
            await gamerService.Add(new AddGamerDto
            {
                NickName = cmd.NickName,
                UserId = userId,
                LocationId = cmd.LocationId,
                BirthDate = cmd.BirthDate,
                GamePlatform = cmd.GamePlatform,
                Gender = cmd.Gender,
                Avatar = cmd.Avatar,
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
using BGame.Application.Gamers.UpdateGamerProfile.Contracts;
using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Application.Gamers.UpdateGamerProfile;

public class UpdateGamerProfileCommandHandler(
    UserService userService,
    GamerService gamerService,
    UnitOfWork unitOfWork) : UpdateGamerProfileHandler
{
    public async Task Handle(
        UpdateGamerProfileCommand command ,
        string userId)
    {
        await unitOfWork.Begin();
        try
        {
            var updateUserDto = new UpdateGamerUserDto()
            {
                Username = command.UserName,
                FirstName = command.FirstName,
                Avatar = command.Avatar,
                LastName = command.LastName,
                Email = command.Email,
            };
           await userService.UpdateGamerUser(userId, updateUserDto);

            var updateGamerDto = new UpdateGamerDto()
            {
                NicKName = command.NicKName,
                CityId = command.CityId,
                PlatformId = command.PlatformId,
            };
            await gamerService.Update(userId, updateGamerDto);
            
            await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
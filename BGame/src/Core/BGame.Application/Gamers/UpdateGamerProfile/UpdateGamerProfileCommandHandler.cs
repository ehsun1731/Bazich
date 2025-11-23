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
            var updateUserDto = new UpdateUserDto()
            {
                UserName = command.UserName,
                FirstName = command.FirstName,
                LastName = command.LastName,
                Email = command.Email,
            };
           await userService.Update(updateUserDto,userId);

            var updateGamerDto = new UpdateGamerDto()
            {
                NicKName = command.NicKName,
                Avatar = command.Avatar,
                CityId = command.CityId,
                PlatformId = command.PlatformId,
            };
          await  gamerService.Update(updateGamerDto,userId);
            
            await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
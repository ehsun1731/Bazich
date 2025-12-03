using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.Application.Gamers.CompleteProfile.Contracts;
using BGame.Application.Gamers.CompleteProfile.Contracts.Command;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.CompleteProfile;

public class CompleteGamerProfileCommandHandler(
    UnitOfWork unitOfWork,
    GamenetService gamenetService,
    UserService userService)
    : CompleteGamerProfileHandler
{
    public async Task Handle(string userId, CompleteGamenetProfileHandlerCommand command)
    {
        await unitOfWork.Begin();
        try
        {
            var dto = new CompleteGamenetProfileDto()
            {
                Address = command.Address,
                CityId = command.CityId,
                Coordinate = new CompleteGamenetProfileCoordinateDto
                {
                    Lat = command.Coordinate.Lat,
                    Long = command.Coordinate.Long,
                },
                PlatformsCount = command.PlatformsCount,
            };
            await gamenetService.CompleteProfile(userId, dto);
            await userService.CompleteProfile(userId);
            await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}

}
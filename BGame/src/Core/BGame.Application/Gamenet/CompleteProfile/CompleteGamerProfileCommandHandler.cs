using BGame.Application.Gamenet.CompleteProfile.Contracts;
using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.CompleteProfile;

public class CompleteGamenetProfileCommandHandler(
    UnitOfWork unitOfWork,
    GamenetService gamenetService,
    UserService userService)
    : CompleteGamenetProfileHandler
{
    public async Task Handle(string userId, CompleteGamenetProfileCommand command)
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
                PlatformsCount = command.PlatformsCount.Select(_ =>
                    new CompleteGamenetProfilePlatformsCountDto()
                    {
                        PlatformId = _.PlatformId,
                        Count = _.Count,
                    }).ToList()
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


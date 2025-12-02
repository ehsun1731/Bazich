using BGame.Application.Gamers.CompleteProfile.Contracts;
using BGame.Application.Gamers.CompleteProfile.Contracts.Command;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Application.Gamers.CompleteProfile;

public class CompleteGamerProfileCommandHandler(
    UnitOfWork unitOfWork,
    GamerService gamerService,
    UserService userService)
    : CompleteGamerProfileHandler
{
    public async Task Handle(string userId, CompleteGamerProfileHandlerCommand command)
    {
        await unitOfWork.Begin();
        try
        {
            var dto = new CompleteGamerProfileDto()
            {
                CityId = command.CityId,
                GameIds = command.GameIds,
                PlatformIds = new List<int>() { command.PlatformId }
            };
            await gamerService.CompleteProfile(userId, dto);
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
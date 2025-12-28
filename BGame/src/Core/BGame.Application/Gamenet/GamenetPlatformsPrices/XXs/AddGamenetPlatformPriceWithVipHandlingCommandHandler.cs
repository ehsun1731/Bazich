using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.XXs;

public class AddGamenetPlatformPriceWithVipHandlingCommandHandler(
    UnitOfWork unitOfWork,
    GamenetPlatformsPriceService gamenetPlatformsPriceService,
    GamenetFacilityService gamenetFacilityService
) : AddGamenetPlatformPriceWithVipHandlingHandler
{
    public async Task Handle(AddGamenetPlatformPriceWithVipHandlingCommand command, long gamenetId)
    {
        await unitOfWork.Begin();
        try
        {
            var gppDto = command.AddGamenetPlatformsPriceDto;
            await gamenetPlatformsPriceService.Add(gppDto, gamenetId);

            var xDto = command.XDto;
            await gamenetFacilityService.VipFacilityAssignment(xDto, gamenetId);
            await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
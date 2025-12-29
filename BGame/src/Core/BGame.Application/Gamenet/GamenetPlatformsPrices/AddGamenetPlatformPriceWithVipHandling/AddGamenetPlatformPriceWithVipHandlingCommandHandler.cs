using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts;
using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling;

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
            var gppDto = new AddGamenetPlatformsPriceDto()
            {
                Count = command.platformsPriceDto.Count,
                IsVip = command.platformsPriceDto.IsVip,
                Title = command.platformsPriceDto.Title,
                PlatformId = command.platformsPriceDto.PlatformId,
                PricePerHour = command.platformsPriceDto.PricePerHour,
            };
            await gamenetPlatformsPriceService.Add(gppDto, gamenetId);

            var facilityDto = new VipFacilityAssignmentDto()
            {
                IsVip = command.facilityDto.IsVip
            };
            await gamenetFacilityService.VipFacilityAssignment(facilityDto, gamenetId);
            await unitOfWork.Commit();
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
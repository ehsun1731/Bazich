using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts;
using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.GamenetPlatformsPrices.Contracts.DTOs.Request;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling;

public class UpdateGamenetPlatformPriceWithVipHandlingCommandHandler(
    UnitOfWork unitOfWork,
    GamenetPlatformsPriceService gamenetPlatformsPriceService,
    GamenetFacilityService gamenetFacilityService
    ): UpdateGamenetPlatformPriceWithVipHandlingHandler
{
    public async Task Handle(
        UpdateGamenetPlatformPriceWithVipHandlingCommand command,
        long gamenetId,
        long id)
    {
        await unitOfWork.Begin();
        try
        {
            var gppDto = new UpdateGamenetPlatformPriceDto()
            {
                Count = command.PlatformsPriceDto.Count,
                IsVip = command.PlatformsPriceDto.IsVip,
                Title = command.PlatformsPriceDto.Title,
                PricePerHour = command.PlatformsPriceDto.PricePerHour,
            };
         await gamenetPlatformsPriceService.Update(gppDto,gamenetId, id);

            var facilityDto = new VipFacilityAssignmentDto()
            {
                IsVip = command.FacilityDto.IsVip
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
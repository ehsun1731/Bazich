namespace BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;

public class UpdateGamenetPlatformPriceWithVipHandlingCommand
{
    public UpdateVipFacilityAssignmentCommand FacilityDto { get; set; }=default!;
    public UpdateGamenetPlatformPriceCommand PlatformsPriceDto { get; set; }=default!;
}
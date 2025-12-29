namespace BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;

public class AddGamenetPlatformPriceWithVipHandlingCommand
{
    public AddGamenetPlatformsPriceCommand platformsPriceDto { get; set; }=default!;
    public VipFacilityAssignmentCommand facilityDto { get; set; }=default!;
}
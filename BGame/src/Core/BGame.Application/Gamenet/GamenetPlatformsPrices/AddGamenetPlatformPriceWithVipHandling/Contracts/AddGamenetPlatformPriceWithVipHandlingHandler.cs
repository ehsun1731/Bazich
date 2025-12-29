using BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts.Commands;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.AddGamenetPlatformPriceWithVipHandling.Contracts;

public interface AddGamenetPlatformPriceWithVipHandlingHandler
{
    public  Task Handle(AddGamenetPlatformPriceWithVipHandlingCommand command,long gamenetId);
}
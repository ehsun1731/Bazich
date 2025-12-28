using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.XXs;

public interface AddGamenetPlatformPriceWithVipHandlingHandler
{
    public  Task Handle(AddGamenetPlatformPriceWithVipHandlingCommand command,long gamenetId);
}
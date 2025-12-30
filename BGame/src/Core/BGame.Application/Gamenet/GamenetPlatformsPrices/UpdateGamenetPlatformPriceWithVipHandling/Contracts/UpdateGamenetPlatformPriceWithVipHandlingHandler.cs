using BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts.Commands;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.UpdateGamenetPlatformPriceWithVipHandling.Contracts;

public interface UpdateGamenetPlatformPriceWithVipHandlingHandler
{
    public Task Handle(
        UpdateGamenetPlatformPriceWithVipHandlingCommand command ,
        long gamenetId,
        long id);
}
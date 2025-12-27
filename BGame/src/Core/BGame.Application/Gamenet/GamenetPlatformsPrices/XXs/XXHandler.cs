using BGame.Application.Gamenet.GamenetPlatformsPrices.XXs.Contracts;

namespace BGame.Application.Gamenet.GamenetPlatformsPrices.XXs;

public interface XXHandler
{
    public  Task Handle(XXCommand command,long gamenetId);
}
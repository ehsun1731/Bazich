using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;

namespace BGame.Application.Gamenet.AddGamenet.Contracts;

public interface AddGamenetHandler : IService
{
    Task<AddGamenetResultCommand> Handle(AddGamenetRequestHandlerCommand cmd , string ip); 
}
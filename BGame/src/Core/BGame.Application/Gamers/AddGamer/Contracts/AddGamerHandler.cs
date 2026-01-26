using BGame.Application.Gamers.AddGamer.Contracts.Commands;

namespace BGame.Application.Gamers.AddGamer.Contracts;

public interface AddGamerHandler : IService
{
   Task<AddGamerResultCommand> Handle(AddGamerRequestHandlerCommand cmd,string ip); 
}
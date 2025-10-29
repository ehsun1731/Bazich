using BGame.Application.Gamers.AddGamer.Contracts.Commands;

namespace BGame.Application.Gamers.AddGamer.Contracts;

public interface AddGamerHandler : IService
{
   Task<BaseUserInformationDto> Handle(AddGamerHandlerCommand cmd); 
}
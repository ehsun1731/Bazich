using BGame.Application.Gamers.AddGamer.Contracts.DTOs;

namespace BGame.Application.Gamers.AddGamer.Contracts;

public interface AddGamerHandler : IService
{
   Task<BaseUserInformationDto> Handle(AddGamerHandlerCommand cmd); 
}
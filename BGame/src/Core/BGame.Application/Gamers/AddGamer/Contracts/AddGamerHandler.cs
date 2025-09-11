using BGame.Application.Gamers.AddGamer.Contracts.DTOs;
using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Response;

namespace BGame.Application.Gamers.AddGamer.Contracts;

public interface IAddGamerHandler : IService
{
   Task<BaseUserInformationDto> Handle(AddGamerHandlerCommand cmd); 
}
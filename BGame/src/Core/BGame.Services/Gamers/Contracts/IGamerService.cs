using BGame.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Services.Gamers.Contracts;

public interface IGamerService : IService
{
    Task Add(AddGamerDto dto);
}
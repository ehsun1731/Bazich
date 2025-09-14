using BGame.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;

namespace BGame.Services.Gamenets.Contracts;

public interface GamenetService : IService
{
    Task Add(AddGamenetDto dto);
}
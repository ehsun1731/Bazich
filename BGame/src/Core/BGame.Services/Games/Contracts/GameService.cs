using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Request;

namespace BGame.Services.Games.Contracts;

public interface GameService : IService
{
    Task<int> Add(AddGameDto addGameDto);
}
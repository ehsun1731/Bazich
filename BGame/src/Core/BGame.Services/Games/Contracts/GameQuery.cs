using BGame.Contracts;
using BGame.Services.Games.Contracts.DTOs.Response;

namespace BGame.Services.Games.Contracts;

public interface GameQuery : IQuery
{
    Task<List<GetGamerPlatformsDto>> GetGamerPlatforms();
    Task<List<GetGameNetPlatformsDto>> GetGameNetPlatforms();
    Task<List<GetAllGamesDto>> GetAllGames();
}
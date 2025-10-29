using BGame.Contracts;
using BGame.Services.Games.Platforms.Contracts.Dtos.Request;

namespace BGame.Services.Games.Platforms.Contracts;

public interface PlatformService : IService
{
    Task Add(AddPlatformDto dto);
}
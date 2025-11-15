using BGame.Contracts;
using BGame.Services.Games.Platforms.Contracts.DTOs.Request;

namespace BGame.Services.Games.Platforms.Contracts;

public interface PlatformService : IService
{
    Task Add(AddPlatformDto dto);
}
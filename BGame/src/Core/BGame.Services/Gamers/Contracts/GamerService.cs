using BGame.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Services.Gamers.Contracts;

public interface GamerService : IService
{
    Task Add(AddGamerDto dto);
    Task Update(UpdateGamerDto updateGamerDto , string userId);
}
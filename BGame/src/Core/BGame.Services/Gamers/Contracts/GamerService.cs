using System.Runtime;
using BGame.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;

namespace BGame.Services.Gamers.Contracts;

public interface GamerService : IService
{
    Task Add(AddGamerDto dto);
    Task Update(string userId, UpdateGamerDto updateGamerDto);
    Task CompleteProfile(string userId, CompleteGamerProfileDto dto);
}
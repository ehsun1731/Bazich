using BGame.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Request;

namespace BGame.Services.Gamenets.Contracts;

public interface GamenetService : IService
{
    Task<long> Add(AddGamenetDto dto);
    Task CompleteProfile(string userId, CompleteGamenetProfileDto dto);
    Task UpdateDirection(UpdateDirectionDto dto, long gamenetId);
}
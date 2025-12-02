using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;

namespace BGame.Services.Gamenets;

public class GamenetAppService(
    UnitOfWork unitOfWork,
    GamenetRepository repository,
    UserRepository userRepository) 
    : GamenetService
{
    public async Task Add(AddGamenetDto dto)
    {
        await StopIfUserIdNotFound(dto.UserId);
        
        var gamenet = new Gamenet
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Licence = dto.Licence,
            LandLinePhone = dto.LandLinePhone,
            Xp = 0,
            Rank = 0,
            IsDeleted = false,
            IsValid = true
         
        };
        
        repository.Add(gamenet);
        await unitOfWork.Save();
    }
    private async Task StopIfUserIdNotFound(string userId)
        => _ = !await userRepository.IdExists(userId)
            ? throw new UserNotFoundException()
            : true;
}
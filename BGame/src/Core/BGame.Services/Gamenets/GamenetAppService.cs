using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetProperties;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets;

public class GamenetAppService(
    UnitOfWork unitOfWork,
    GamenetRepository repository) : GamenetService
{
    public async Task Add(AddGamenetDto dto)
    {
        var gamenet = new Gamenet
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Licence = dto.Licence,
            LandLinePhone = dto.LandLinePhone,
            Direction = new GamenetDirection()
            {
                Address = dto.Address,
                CityId = dto.CityId,
                Coordinate = new Coordinate(
                    dto.Location.Lat,
                    dto.Location.Long)
            }
        };
        repository.Add(gamenet);
        await unitOfWork.Save();
    }
}
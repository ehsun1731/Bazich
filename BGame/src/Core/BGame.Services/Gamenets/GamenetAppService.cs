using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.Platforms;
using BGame.Entities.Infrastructure.Entities.Coordinates;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs;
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
            NationalCode = dto.National,
            Licence = dto.Licence,
            Address = dto.Address,
            LandLinePhone = dto.LandLinePhone,
            CityId = dto.CityId,
            PlatformCount = new PlatformCount
            {
                ComputerCount = dto.PlatformCount.PcCount,
                Ps4Count = dto.PlatformCount.Ps4Count,
                Ps5Count = dto.PlatformCount.Ps5Count,
                XboxCount = dto.PlatformCount.XBoxCount
            },
            Coordinate = new Coordinate
            {
                Latitude = dto.Location.Lat,
                Longitude = dto.Location.Long
            }
        };
        repository.Add(gamenet);
        await unitOfWork.Save();
    }
}
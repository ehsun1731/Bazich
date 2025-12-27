using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Entities.Gamenets.GamenetPlatformsPrices;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Contracts.DTOs.Request;
using BGame.Services.Gamenets.GamenetPlatformsPrices.Exceptions;
using BGame.Services.Games.Platforms.Contracts;
using BGame.Services.Games.Platforms.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetPlatformsPrices;

public class GamenetPlatformsPriceAppService(
    UnitOfWork unitOfWork,
    GamenetPlatformsPriceRepository repository,
    GamenetPlatformCountRepository countRepository,
    GamenetRepository gamenetRepository,
    PlatformRepository platformRepository
) : GamenetPlatformsPriceService
{
    public async Task Add(AddGamenetPlatformsPriceDto dto, long gamenetId)
    {
        await StopIfGamenetIdNotExists(gamenetId);
        await StopIfPlatformIdNotExists(dto.PlatformId);
        await StopIfGamenetPlatformPriceTitleExists(dto.Title);
        var platformCount = await countRepository
            .FindByGamenetIdAndPlatformId(dto.PlatformId, gamenetId);
        StopIfPlatformCountNotFound(platformCount);

        var gamenetPlatformsPrice = new GamenetPlatformsPrice()
        {
            Title = dto.Title,
            Count = dto.Count,
            PricePerHour = dto.PricePerHour,
            IsVip = dto.IsVip,
            GamenetPlatformCount = platformCount!,
            GamenetPlatformCountId = platformCount!.Id
        };
        
        repository.Add(gamenetPlatformsPrice);
       await unitOfWork.Save();


    }

    private async Task StopIfGamenetPlatformPriceTitleExists(string title)
        => _ = await repository.TitleExists(title)
            ? throw new GamenetPlatformPriceTitleExistsException()
            : true;

    private void StopIfPlatformCountNotFound(
        GamenetPlatformCount? platformCount)
        => _ = platformCount ??
               throw new GamenetPlatformCountNotFoundException();


    private async Task StopIfPlatformIdNotExists(int platformId)
        => _ =! await platformRepository.IdExists(platformId)
            ? throw new PlatformNotFoundException()
            : true;

    private async Task StopIfGamenetIdNotExists(long gamenetId)
        => _ =! await gamenetRepository.IdExists(gamenetId)
            ? throw new GamenetNotFoundException()
            : true;
}
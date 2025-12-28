using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountAppService(
    UnitOfWork unitOfWork,
    GamenetPlatformCountRepository repository,
    GamenetRepository gamenetRepository
) : GamenetPlatformCountService
{
    public async Task Update(UpdateGamenetPlatformsCountsDto dto, long gamenetId)
    {
        var gamenet = await gamenetRepository.FindWithPlatformsWithPlatformPricesById(gamenetId);
        StopIfGamenetNotFound(gamenet);

        foreach (var item in dto.Items)
        {
            var platform = gamenet!.Platforms
                .FirstOrDefault(x => x.PlatformId == item.PlatformId);
            StopIfGamenetPlatformCountNotFound(platform);
                
            var totalPricesCount = platform!.PlatformsPrices.Sum(x => x.Count);
            StopIfSlotCountLessThanPrices(totalPricesCount, item.Count);
            UpdateExtensions.SetIfChanged(
                platform!.SlotCount,
                item.Count,
                v => platform.SlotCount = v
            );
        }

        // var platformsMap = gamenet!.Platforms.ToDictionary(x => x.PlatformId);
        //
        // foreach (var item in dto.Items)
        // {
        //     if (!platformsMap.TryGetValue(item.PlatformId, out var platform))
        //         throw new GamenetPlatformCountNotFoundException();
        //
        //   
        //     var totalPricesCount = platform.PlatformsPrices.Sum(x => x.Count);
        //
        //     StopIfSlotCountLessThanPrices(platform!, item.Count);
        //
        //     UpdateExtensions.SetIfChanged(
        //         platform.SlotCount,
        //         item.Count,
        //         v => platform.SlotCount = v
        //     );
        // }
        await unitOfWork.Save();
    }

    private void StopIfSlotCountLessThanPrices(int totalPricesCount,
        int newSlotCount)
        => _ = newSlotCount < totalPricesCount
            ? throw new NewSlotCountLessThanPricesCountException()
            : true;
    

    private void StopIfGamenetPlatformCountNotFound(
        GamenetPlatformCount? platform)
        => _ = platform ??
               throw new GamenetPlatformCountNotFoundException();

    private void StopIfGamenetNotFound(Gamenet? gamenet)
        => _ = gamenet ??
               throw new GamenetNotFoundException();
}
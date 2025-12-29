using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetPlatformCounts.Exceptions;
using BGame.Services.Games.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetPlatformCounts;

public class GamenetPlatformCountAppService(
    UnitOfWork unitOfWork,
    GamenetPlatformCountRepository repository,
    GamenetRepository  gamenetRepository
) : GamenetPlatformCountService
{
    public async Task Update(UpdateGamenetPlatformsCountsDto dto, long gamenetId)
    {
        await StopIfGamenetNotFound(gamenetId);
        var platforms = await repository.FindAllByGamenetId(gamenetId);
        StopIfGamenetPlatformCountNotFound(platforms, dto.Items);
        await StopIfAnyNewCountIsLessThanMinLimitCount(gamenetId, dto.Items);

        platforms.ForEach(p =>
        {
            var newPlatform =
                dto.Items.First(_ => _.PlatformId == p.PlatformId);
            if (newPlatform.Count != p.SlotCount)
            {
                p.SlotCount = newPlatform.Count;
            }
        });
        
        await unitOfWork.Save();
    }

    private async Task StopIfAnyNewCountIsLessThanMinLimitCount(long gamenetId,
        List<UpdateGamenetPlatformsCounts> newPlatformCounts)
    {
        var limits =
            await repository.GetMinLimitSlotCountByGamenetId(gamenetId);
        var condition = limits.Any(l =>
            newPlatformCounts.Any(npc =>
                npc.PlatformId == l.PlatformId &&
                npc.Count < l.MinLimitSlotCount));
        if (condition)
            throw new NewSlotCountLessThanPricesCountException();
    }

    private void StopIfGamenetPlatformCountNotFound(
        List<GamenetPlatformCount> platform,
        List<UpdateGamenetPlatformsCounts> newPlatformCounts)
        => _ = platform.Count != newPlatformCounts.Count
            ? throw new GamenetPlatformCountNotFoundException()
            : true;

    private async Task StopIfGamenetNotFound(long gamenetId)
        => _ = !await gamenetRepository.IdExists(gamenetId)
            ? throw new GamenetNotFoundException()
            : true;
}
using BGame.Contracts;
using BGame.Entities.Gamenets.GamenetPlatformCounts;
using BGame.Services.Gamenets.GamenetPlatformCounts.Contracts.DTOs.Responses;

namespace BGame.Services.Gamenets.GamenetPlatformCounts.Contracts;

public interface GamenetPlatformCountRepository : IRepository
{
    Task<List<GetMinLimitSlotCountDto>> GetMinLimitSlotCountByGamenetId(
        long gamenetId);

    Task<List<GamenetPlatformCount>> FindAllByGamenetId(
        long gamenetId);

    Task<GetIdAndRemainingCountDto?>
        GetIdAndRemainingCountByGamenetIdAndPlatformId(int platformId,
            long gamenetId);


    Task<int> GetRemainingCountById(long id);
}
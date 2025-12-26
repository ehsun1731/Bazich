
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetFacilities;

public class GamenetFacilityAppService(
    UnitOfWork unitOfWork,
    GamenetFacilityRepository facilityRepository,
    GamenetRepository gamenetRepository
    ) : GamenetFacilityService
{
    public async Task Update(UpdateGamenetFacilityDto dto, long gamenetId)
    {
        var gamenet = await gamenetRepository.FindGamenetWithFacilitiesById(
            gamenetId);
        
        var activeFacilityIds = dto.Facilities
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToList()
            .Distinct();

        gamenet!.Facilities.SyncByKey(
            activeFacilityIds,
            f => f.FacilityId,
            facilityId => new GamenetFacility
            {
                GamenetId = gamenetId,
                FacilityId = facilityId
            });
        
        await unitOfWork.Save();
    }
}
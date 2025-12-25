using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts.DTOs.
    Requests;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetFacilities.Facilities;

public class FacilityAppService(
    UnitOfWork unitOfWork,
    FacilityRepository facilityRepository,
    GamenetRepository gamenetRepository
) : FacilityService
{
    public async Task Update(UpdateFacilityDto dto, long gamenetId)
    {
        var gamenet =
            await gamenetRepository.FindGamenetWithFacilitiesById(
                gamenetId);
        // var activeFacilities = dto.Facilities
        //     .Where(item => item.IsActive)
        //     .Select(gF => new GamenetFacility()
        //     {
        //         GamenetId = gamenetId,
        //         FacilityId = gF.Id
        //     }).ToList();
        //
        // gamenet.Facilities.SyncList(activeFacilities);
        var activeFacilityIds = dto.Facilities
            .Where(x => x.IsActive)
            .Select(x => x.Id)
            .ToList();
        
        gamenet.Facilities.SyncByKey(
            activeFacilityIds, f => f.FacilityId,
            facilityId => new GamenetFacility
            {
                GamenetId = gamenetId, 
                FacilityId = facilityId
                
            });
        await unitOfWork.Save();
    }
}
using BGame.Entities.Gamenets;
using BGame.Entities.Gamenets.GamenetFacilities;
using BGame.Services.Common.Tools.UpdateExtentions;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Exceptions;
using BGame.Services.Gamenets.GamenetFacilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamenets.GamenetFacilities;

public class GamenetFacilityAppService(
    UnitOfWork unitOfWork,
    GamenetFacilityRepository repository,
    GamenetRepository gamenetRepository,
    FacilityRepository facilityRepository
) : GamenetFacilityService
{
    public async Task Update(UpdateGamenetFacilityDto dto, long gamenetId)
    {
        var facilities = dto.Facilities
            .DistinctBy(_ => _.Id)
            .ToList();
        await StopIfSomeFacilitiesNotFound(
            facilities
                .Select(_ => _.Id)
                .ToList());
        var gamenet = await gamenetRepository.FindWithFacilitiesById(
            gamenetId);
        StopIfGamenetNotFound(gamenet);

        var facilityTitle = "VIP";
        var vipFacilityId =
            await facilityRepository.FindIdByTitle(facilityTitle);
        if (await gamenetRepository.VipPlatformsPriceExists(gamenetId))
            dto.Facilities.First(_ => _.Id == vipFacilityId).IsActive = true;

        var activeFacilityIds = facilities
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

    public async Task VipFacilityAssignment(VipFacilityAssignmentDto dto, long gamenetId)
    {
        await StopIfGamenetIdNotExists(gamenetId);
        var facilityTitle = "VIP";
        var vipFacilityId =
            await facilityRepository.FindIdByTitle(facilityTitle);
        if (
            !await gamenetRepository.VipPlatformsPriceExists(gamenetId) &&
            !await repository.UsedByGamenet(vipFacilityId,gamenetId) &&
            dto.IsVip
            )
        {
            var gamenetFacility = new GamenetFacility()
            {
                GamenetId = gamenetId,
                FacilityId = vipFacilityId
            };
            repository.Add(gamenetFacility);
            await unitOfWork.Save();
        }
    }

    private async Task StopIfGamenetIdNotExists(long gamenetId)
    => _ = !await gamenetRepository.IdExists(gamenetId)
        ? throw new GamenetNotFoundException()
        : true;

    private void StopIfGamenetNotFound(Gamenet? gamenet)
        => _ = gamenet is null
            ? throw new GamenetNotFoundException()
            : true;

    private async Task StopIfSomeFacilitiesNotFound(List<int> gameIds)
        => _ = !await facilityRepository.AllIdsExists(gameIds)
            ? throw new SomeFacilitiesNotFoundException()
            : true;
}
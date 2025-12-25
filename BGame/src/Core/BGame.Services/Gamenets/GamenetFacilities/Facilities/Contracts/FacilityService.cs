using BGame.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts.DTOs.Requests;

namespace BGame.Services.Gamenets.GamenetFacilities.Facilities.Contracts;

public interface FacilityService : IService
{
    Task Update(UpdateFacilityDto dto,long gamenetId);
}
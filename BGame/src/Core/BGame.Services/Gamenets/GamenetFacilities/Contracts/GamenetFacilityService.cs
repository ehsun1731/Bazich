using BGame.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Requests;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts;

public interface GamenetFacilityService : IService
{
    public Task Update(UpdateGamenetFacilityDto dto, long gamenetId);
    Task VipFacilityAssignment(VipFacilityAssignmentDto dto, long gamenetId);
}
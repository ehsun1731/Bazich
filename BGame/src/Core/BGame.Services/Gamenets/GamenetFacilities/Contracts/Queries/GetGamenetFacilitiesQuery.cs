using BGame.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;

public interface GetGamenetFacilitiesQuery : IQuery
{
    Task<List<GetGamenetFacilitiesQueryDto>> Execute(long gamenetId);
}
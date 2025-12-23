using BGame.Contracts;
using BGame.Services.Gamenets.GamenetFacilities.Contracts.DTOs;

namespace BGame.Services.Gamenets.GamenetFacilities.Contracts.Queries;

public interface GetGamenetFacilitiesQuery : IQuery
{
    Task<List<GetGamenetFacilitiesQueryDto>> Execute(string gamenetUserId);
}
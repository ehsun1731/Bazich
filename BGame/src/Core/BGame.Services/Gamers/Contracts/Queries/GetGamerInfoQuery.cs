using BGame.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Response;

namespace BGame.Services.Gamers.Contracts.Queries;

public interface GetGamerInfoQuery : IQuery
{
    Task<GetGamerInfoDto> GetGamerInfoQuery(string userId);
}
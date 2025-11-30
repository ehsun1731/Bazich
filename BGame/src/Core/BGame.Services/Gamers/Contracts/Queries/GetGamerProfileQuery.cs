using BGame.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Response;

namespace BGame.Services.Gamers.Contracts.Queries;

public interface GetGamerProfileQuery : IQuery
{
    Task<GetGamerProfileQueryDto> Execute(string userId);
}
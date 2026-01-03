using BGame.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;

public interface GetGamenetWorkSchedulesQuery : IQuery
{
    Task<List<GetGamenetWorkSchedulesQueryDto?>> Execute(long gamenetId);
}
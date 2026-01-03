using BGame.Contracts;
using BGame.Entities.Infrastructure.Enums;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;

namespace BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;

public interface GetGamenetWorkScheduleQuery : IQuery
{
    Task<GetGamenetWorkScheduleQueryDto?> Execute(long id);
}
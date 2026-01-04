using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts;
using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts.Commands;
using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.DTOs.Queries;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts.Queries;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.WorkSchedules;

public class WorkScheduleController(
    CurrentUserService  currentUser,
    GamenetWorkScheduleService service,
    GetGamenetWorkScheduleQuery getGamenetWorkScheduleQuery,
     GetGamenetWorkSchedulesQuery gamenetWorkSchedulesQuery,
     AddGamenetWorkScheduleWithDaysHandler addGamenetWorkScheduleWithDaysHandler
    ) : BaseApiController
{
    [HttpDelete("{id}")]
    public async Task DeleteWorkSchedule([FromRoute] int id)
    {
        await service.Delete(id);
    }

    [HttpGet]
    public async Task<List<GetGamenetWorkSchedulesQueryDto?>>
        GetGamenetWorkSchedulesQuery()
    {
        long gamenetId = (long)currentUser.GamenetId!;
         return await gamenetWorkSchedulesQuery.Execute(gamenetId);
    }

    [HttpGet("{id}")]
    public async Task<GetGamenetWorkScheduleQueryDto?> GetGamenetWorkScheduleQuery(
            [FromRoute] int id)
    {
      return  await getGamenetWorkScheduleQuery.Execute(id);
    }

    [HttpPost]
    public async Task AddGamenetWorkScheduleWithDays(
       [FromBody] AddGamenetWorkScheduleWithDaysCommand command )
    {
        long gamenetId = (long)currentUser.GamenetId!;
        await addGamenetWorkScheduleWithDaysHandler.Handle(command, gamenetId);
    }
}
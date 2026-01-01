using BGame.RestApi.Config.Api;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Gamenets.GamenetWorkSchedules.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace BGame.RestApi.Controllers.Gamenets.WorkSchedules;

public class WorkScheduleController(
    CurrentUserService  currentUser,
    GamenetWorkScheduleService service
    ) : BaseApiController
{
    [HttpDelete("{id}")]
    public async Task DeleteWorkSchedule([FromRoute] int id)
    {
        await service.Delete(id);
    }
}
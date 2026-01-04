using BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts.Commands;

namespace BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts;

public interface AddGamenetWorkScheduleWithDaysHandler : IService
{
    Task Handle(AddGamenetWorkScheduleWithDaysCommand command, long gamenetId);
}
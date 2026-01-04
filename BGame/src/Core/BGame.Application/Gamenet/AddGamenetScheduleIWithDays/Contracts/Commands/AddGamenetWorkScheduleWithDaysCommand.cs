using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.ValidationAttributes;

namespace BGame.Application.Gamenet.AddGamenetScheduleIWithDays.Contracts.Commands;

public class AddGamenetWorkScheduleWithDaysCommand
{
    [ValidWeekdays] public List<int> Weekdays { get; set; } = [];

    [Required] public DateTime Start { get; set; }

    [Required] public DateTime End { get; set; }
}

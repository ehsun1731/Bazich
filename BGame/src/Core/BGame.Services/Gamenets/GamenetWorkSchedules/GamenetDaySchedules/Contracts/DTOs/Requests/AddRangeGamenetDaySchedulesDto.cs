using System.ComponentModel.DataAnnotations;
using BGame.Entities.Infrastructure.ValidationAttributes;

namespace
    BGame.Services.Gamenets.GamenetWorkSchedules.GamenetDaySchedules.Contracts.
    DTOs.Requests;

public class AddRangeGamenetDaySchedulesDto
{
    [ValidWeekdays] public List<int> Weekdays { get; set; } = [];

    [Required] public DateTime Start { get; set; }

    [Required] public DateTime End { get; set; }
}
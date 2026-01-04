using System.ComponentModel.DataAnnotations;

namespace BGame.Entities.Infrastructure.ValidationAttributes;

public class ValidWeekdaysAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value,
        ValidationContext validationContext)
    {
        if (value is not IEnumerable<int> days || !days.Any())
            return new ValidationResult("");
        
        if (days.Any(d => d < 1 || d > 7))
            return new ValidationResult("");

        return ValidationResult.Success;
    }
}
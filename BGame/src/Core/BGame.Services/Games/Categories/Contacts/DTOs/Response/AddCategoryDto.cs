using System.ComponentModel.DataAnnotations;

namespace BGame.Services.Games.Categories.Contacts.DTOs.Response;

public class AddCategoryDto
{
    [Required, MaxLength(100)] public string Title { get; set; } = default!;
    [MaxLength(250)] public string? Description { get; set; }
}
using BGame.Contracts;
using BGame.Services.Games.Categories.Contacts.DTOs.Response;

namespace BGame.Services.Games.Categories.Contacts;

public interface CategoryService : IService
{
    Task Add(AddCategoryDto dto);
}
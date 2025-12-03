using System.Security.Cryptography;
using BGame.Entities.Games.Categories;
using BGame.Services.Games.Categories.Contacts;
using BGame.Services.Games.Categories.Contacts.DTOs.Response;
using BGame.Services.Games.Categories.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Games.Categories;

public class CategoryAppService (
    UnitOfWork unitOfWork,
    CategoryRepository repository)
    : CategoryService
{
    public async Task Add(AddCategoryDto dto)
    {
        await StopIfCategoryTitleAlreadyExists(dto.Title);
        
        var category = new Category()
        {
            Title = dto.Title,
            Description = dto.Description,
        };
        
        repository.Add(category);
        await unitOfWork.Save();
    }

    private async Task StopIfCategoryTitleAlreadyExists(string title)
        => _ = await repository.TitleExists(title)
            ? throw new CategoryTitleAlreadyExistsException()
            : true;
}
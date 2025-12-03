using BGame.Contracts;
using BGame.Entities.Games.Categories;

namespace BGame.Services.Games.Categories.Contacts;

public interface CategoryRepository : IRepository
{
    Task<bool> AllIdsExists(List<int> categoryIds);
    void Add(Category category);
    Task<bool> TitleExists(string title);
}
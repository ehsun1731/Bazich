using BGame.Contracts;

namespace BGame.Services.Games.Categories.Contacts;

public interface CategoryRepository : IRepository
{
    Task<bool> DoAllIdsExists(List<int> categoryIds);
}
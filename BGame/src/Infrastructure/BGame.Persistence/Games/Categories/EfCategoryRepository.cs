using BGame.Entities.Games.Categories;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Categories.Contacts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Categories;

public class EfCategoryRepository(EfDataContext context) : CategoryRepository
{
    public async Task<bool> DoAllIdsExists(List<int> categoryIds)
    => await context.Set<Category>().Where(_ =>
        categoryIds.Contains(_.Id)).CountAsync() == categoryIds.Count;
}
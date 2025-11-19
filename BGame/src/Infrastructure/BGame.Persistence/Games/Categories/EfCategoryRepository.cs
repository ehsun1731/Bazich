using BGame.Entities.Games.Categories;
using BGame.Persistence.DataContext;
using BGame.Services.Games.Categories.Contacts;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Games.Categories;

public class EfCategoryRepository(EfDataContext context) : CategoryRepository
{
    private readonly DbSet<Category> _categories = context.Set<Category>();

    public async Task<bool> AllIdsExists(List<int> categoryIds)
        => await _categories.Where(_ =>
            categoryIds.Contains(_.Id)).CountAsync() == categoryIds.Count;
}
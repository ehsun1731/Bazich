using BGame.Persistence.Games.Categories;
using BGame.Persistence.UnitOfWorks;
using BGame.Services.Games.Categories;
using BGame.Services.Games.Categories.Contacts;

namespace BGame.TestTools.Games.Categories;

public static class CategoryServiceFactory
{
    public static CategoryService Generate(EfDataContext context)
    {
        var repository = new EfCategoryRepository(context);
        var unitOfWork = new EfUnitOfWork(context);
        return new CategoryAppService(
            unitOfWork,
            repository);
    }
}
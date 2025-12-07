using BGame.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace BGame.RestApi.Config.Database;

public static class DatabaseExtensions
{
    public static IServiceCollection AddAppSqlDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<EfDataContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }
}
using BGame.Infrastructure.Storage;

namespace BGame.RestApi.Config.Storage;

public static class MinioExtensions
{
    public static IServiceCollection AddMinioSettings(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<MinioSettings>(configuration.GetSection("Minio"));
        return services;
    }
}
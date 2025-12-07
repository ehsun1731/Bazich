using Microsoft.Extensions.DependencyInjection;

namespace BGame.RestApi.Config.Cors;

public static class CorsExtensions
{
    private const string AllowAllPolicy = "AllowAllOrigins";

    public static IServiceCollection AddAppCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy(AllowAllPolicy, policy =>
            {
                policy.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        return services;
    }

    public static string GetAllowAllPolicyName() => AllowAllPolicy;
}
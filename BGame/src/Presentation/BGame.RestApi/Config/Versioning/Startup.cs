using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Models;

namespace BGame.RestApi.Config.Versioning;

internal static class Startup
{
    public static IServiceCollection AddVersionedSwagger(
        this IServiceCollection services, string apiVersion)
    {
        // Versioning setup
        services.AddApiVersioning(options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            var parts = apiVersion.Split('.');
            options.DefaultApiVersion = new ApiVersion(
                int.Parse(parts[0]),
                int.Parse(parts[1])
            );
            options.ReportApiVersions = true;
        });

        // ApiExplorer for Swagger + Versioning
        services.AddVersionedApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Configure Swagger for multiple API versions
        services.AddSwaggerGen(options =>
        {
            var provider = services.BuildServiceProvider()
                .GetRequiredService<IApiVersionDescriptionProvider>();

            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, new OpenApiInfo
                {
                    Title = $"BGame API {description.ApiVersion}",
                    Version = description.ApiVersion.ToString()
                });
            }
        });

        return services;
    }
}
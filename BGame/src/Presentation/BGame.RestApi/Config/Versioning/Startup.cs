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
        services.AddApiVersioning(setupAction: options =>
        {
            options.AssumeDefaultVersionWhenUnspecified = true;
            var parts = apiVersion.Split(separator: '.');
            options.DefaultApiVersion = new ApiVersion(
                majorVersion: int.Parse(s: parts[0]),
                minorVersion: int.Parse(s: parts[1])
            );
            options.ReportApiVersions = true;
        });

        // ApiExplorer for Swagger + Versioning
        services.AddVersionedApiExplorer(setupAction: options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // Configure Swagger for multiple API versions
        services.AddSwaggerGen(setupAction: options =>
        {
            var provider = services.BuildServiceProvider()
                .GetRequiredService<IApiVersionDescriptionProvider>();

            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(name: description.GroupName, info: new OpenApiInfo
                {
                    Title = $"BGame API {description.ApiVersion}",
                    Version = description.ApiVersion.ToString()
                });
            }
        });

        return services;
    }
}
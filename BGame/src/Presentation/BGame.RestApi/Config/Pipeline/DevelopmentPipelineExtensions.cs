using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace BGame.RestApi.Config.Pipeline;

public static class DevelopmentPipelineExtensions
{
    public static IApplicationBuilder UseDevelopmentPipeline(this IApplicationBuilder app)
    {
        app.UseSwagger();

        var provider = app.ApplicationServices.GetRequiredService<IApiVersionDescriptionProvider>();
        app.UseSwaggerUI(options =>
        {
            foreach (var description in provider.ApiVersionDescriptions)
            {
                options.SwaggerEndpoint(
                    $"/swagger/{description.GroupName}/swagger.json",
                    description.GroupName.ToUpperInvariant());
            }
        });

        return app;
    }
}
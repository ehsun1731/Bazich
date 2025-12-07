using BGame.RestApi.Config.Api.Attributes;

namespace BGame.RestApi.Config.Api;

internal static class ServiceCollectionExtensions
{
    public static IMvcBuilder AddCustomConventions(this IMvcBuilder builder)
    {
        builder.AddMvcOptions(options =>
        {
            options.Conventions.Add(new RouteSuffixConvention());
        });

        return builder;
    }
}
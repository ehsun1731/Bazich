using BGame.RestApi.Config.BaseAPI;
using BGame.RestApi.Config.BaseAPI.Attributes;

namespace BGame.RestApi.Config.Conventions;

internal static class ServiceCollectionExtensions
{
    public static IMvcBuilder AddCustomConventions(this IMvcBuilder builder)
    {
        builder.AddMvcOptions(setupAction: options =>
        {
            options.Conventions.Add(item: new RouteSuffixConvention());
        });

        return builder;
    }
}
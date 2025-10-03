using BGame.RestApi.Config.BaseAPI;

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
using BGame.RestApi.Config.BaseAPI;

namespace BGame.RestApi.Config.Conventions;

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
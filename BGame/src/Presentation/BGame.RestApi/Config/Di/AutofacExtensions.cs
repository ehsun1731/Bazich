using Autofac;
using Autofac.Extensions.DependencyInjection;

namespace BGame.RestApi.Config.Di;

public static class AutofacExtensions
{
    public static IHostBuilder UseAutofacDI(this IHostBuilder hostBuilder)
    {
        return hostBuilder
            .UseServiceProviderFactory(new AutofacServiceProviderFactory())
            .ConfigureContainer<ContainerBuilder>(containerBuilder =>
            {
                containerBuilder.RegisterModule(new DependencyInjectionModule());
            });
    }
}
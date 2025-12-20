using Autofac;
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Contracts;
using BGame.Infrastructure.ClientIps;
using BGame.Infrastructure.CurrentUsers;
using BGame.Infrastructure.DateTimes.Services;
using BGame.Infrastructure.Identity;
using BGame.Infrastructure.Security;
using BGame.Infrastructure.Storage;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Interfaces.ClientIps;
using BGame.Services.Common.Interfaces.CurrentUsers;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Common.Interfaces.Storages;
using BGame.Services.Users.Contracts;

namespace BGame.RestApi.Config.Di;

public class DependencyInjectionModule : Module
{
    
    protected override void Load(ContainerBuilder builder)
    {
        var serviceAssembly = typeof(UserService).Assembly;
        var repositoryAssembly  = typeof(EfDataContext).Assembly;
        var applicationAssembly = typeof(AddGamerHandler).Assembly;
        
        builder.RegisterType<EfDataContext>()
            .AsSelf()
            .InstancePerLifetimeScope();
        
        builder.RegisterAssemblyTypes(repositoryAssembly)
            .AssignableTo<IRepository>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(serviceAssembly)
            .AssignableTo<IService>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        

        builder.RegisterAssemblyTypes(applicationAssembly)
            .AssignableTo<IService>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();

        
        builder.RegisterType<IdentityService>()
            .As<IIdentityService>()
            .SingleInstance();
        
        builder.RegisterType<TokenService>()
            .As<ITokenService>()
            .SingleInstance();
        
        
        builder.RegisterType<CurrentUserAppService>()
            .As<CurrentUserService>()
            .SingleInstance();

        builder.RegisterType<HttpContextAccessor>()
            .As<IHttpContextAccessor>()
            .SingleInstance();
        
        builder.RegisterType<DateTimeAppService>()
            .As<DateTimeService>()
            .InstancePerLifetimeScope();
        
        builder.RegisterType<JwtSettings>()
            .AsSelf()
            .SingleInstance();
        
        builder.RegisterAssemblyTypes(repositoryAssembly)
            .AssignableTo<IQuery>()
            .AsImplementedInterfaces()
            .InstancePerLifetimeScope();
        
        builder.RegisterType<StorageService>()
            .As<IStorageService>()
            .SingleInstance();
        
        builder.RegisterType<MinioSettings>()
            .AsSelf()
            .SingleInstance();

        builder.RegisterType<ClientIpAppService>()
            .As<ClientIpService>()
            .InstancePerLifetimeScope();

        builder.RegisterType<HttpContextAccessor>()
            .As<IHttpContextAccessor>()
            .SingleInstance();
        
        
        base.Load(builder);
    }
}
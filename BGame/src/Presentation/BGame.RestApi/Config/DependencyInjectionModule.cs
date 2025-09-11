using Autofac;
using Autofac.Core;
using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Contracts;
using BGame.Infrastructure.Identity;
using BGame.Infrastructure.Security;
using BGame.Infrastructure.Storage;
using BGame.Persistence.DataContext;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Common.Interfaces.Storages;
using BGame.Services.Users.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BGame.RestApi.Config;

public class DependencyInjectionModule : Autofac.Module
{
    
    protected override void Load(ContainerBuilder builder)
    {
        var serviceAssembly = typeof(IUserService).Assembly;
        var repositoryAssembly  = typeof(EfDataContext).Assembly;
        var applicationAssembly = typeof(IAddGamerHandler).Assembly;
        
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
        
        
        base.Load(builder);
    }
}
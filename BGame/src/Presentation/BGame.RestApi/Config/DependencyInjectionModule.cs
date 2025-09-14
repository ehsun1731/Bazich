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
using IdentityService = BGame.Services.Common.Interfaces.identity.IdentityService;
using TokenService = BGame.Services.Common.Interfaces.Security.TokenService;

namespace BGame.RestApi.Config;

public class DependencyInjectionModule : Autofac.Module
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

        
        builder.RegisterType<Infrastructure.Identity.IdentityService>()
            .As<IdentityService>()
            .SingleInstance();
        
        builder.RegisterType<Infrastructure.Security.TokenService>()
            .As<TokenService>()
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
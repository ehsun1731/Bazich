using System.Text;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using BGame.Infrastructure.Security;
using BGame.Infrastructure.Storage;
using BGame.Persistence.DataContext;
using BGame.RestApi.Config;
using BGame.RestApi.Config.BaseAPI;
using BGame.RestApi.Config.Conventions;
using BGame.RestApi.Config.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

var builder = WebApplication.CreateBuilder(args: args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// VersionApi
builder.Services.AddVersionedSwagger(apiVersion: ApiVersionConstants.Current);
// Conventions
builder.Services.AddControllers().AddCustomConventions(); 

// DbContext
builder.Services
    .AddDbContext<EfDataContext>(
        optionsAction: option => option.UseSqlServer(
            connectionString: builder.Configuration.GetConnectionString(name: "DefaultConnection")));

// Jwt & Minio config
builder.Services.Configure<JwtSettings>(
    config: builder.Configuration.GetSection(key: "Jwt"));
var jwtSettings = builder.Configuration.GetSection(key: "Jwt").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(s: jwtSettings.Secret);

builder.Services.Configure<MinioSettings>(
    config: builder.Configuration.GetSection(key: "Minio"));

// Authentication & Authorization
builder.Services.AddAuthentication(configureOptions: x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(configureOptions: x =>
{
    x.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(key: key),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        ValidateIssuer = true,
        ValidateAudience = true
    };
});

builder.Services.AddAuthorization(configure: x =>
{
    x.AddPolicy(name: "Admin",
        configurePolicy: p => p.RequireClaim(claimType: "admin", allowedValues: "true"));

    x.AddPolicy(name: "Gamenet",
        configurePolicy: p => p.RequireAssertion(handler: c =>
            c.User.HasClaim(match: m => m is { Type: "gamenet", Value: "true" })));

    x.AddPolicy(name: "Gamer",
        configurePolicy: p => p.RequireAssertion(handler: c =>
            c.User.HasClaim(match: m => m is { Type: "gamer", Value: "true" })));

    x.AddPolicy(name: "Staff",
        configurePolicy: p => p.RequireAssertion(handler: c =>
            c.User.HasClaim(match: m => m is { Type: "staff", Value: "true" })));
});

// CORS
builder.Services.AddCors(setupAction: options =>
{
    options.AddPolicy(name: "AllowAllOrigins",
        configurePolicy: builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Autofac
builder.Host.UseServiceProviderFactory(factory: new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(configureDelegate: containerBuilder =>
{
    containerBuilder.RegisterModule(module: new DependencyInjectionModule());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    // Swagger UI for all versions
    var provider =
        app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwaggerUI(setupAction: options =>
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                url: $"/swagger/{description.GroupName}/swagger.json",
                name: description.GroupName.ToUpperInvariant());
        }
    });

    app.MapScalarApiReference();
    app.MapControllers();
    app.UseDeveloperExceptionPage();
}

app.UseCors(policyName: "AllowAllOrigins");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.Run();
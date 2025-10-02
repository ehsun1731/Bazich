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

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// VersionApi
builder.Services.AddVersionedSwagger(ApiVersionConstants.Current);
// Conventions
builder.Services.AddControllers().AddCustomConventions(); 

// DbContext
builder.Services
    .AddDbContext<EfDataContext>(
        option => option.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));

// Jwt & Minio config
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

builder.Services.Configure<MinioSettings>(
    builder.Configuration.GetSection("Minio"));

// Authentication & Authorization
builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(x =>
{
    x.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        ValidateIssuer = true,
        ValidateAudience = true
    };
});

builder.Services.AddAuthorization(x =>
{
    x.AddPolicy("Admin",
        p => p.RequireClaim("admin", "true"));

    x.AddPolicy("Gamenet",
        p => p.RequireAssertion(c =>
            c.User.HasClaim(m => m is { Type: "gamenet", Value: "true" })));

    x.AddPolicy("Gamer",
        p => p.RequireAssertion(c =>
            c.User.HasClaim(m => m is { Type: "gamer", Value: "true" })));

    x.AddPolicy("Staff",
        p => p.RequireAssertion(c =>
            c.User.HasClaim(m => m is { Type: "staff", Value: "true" })));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Autofac
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());
builder.Host.ConfigureContainer<ContainerBuilder>(containerBuilder =>
{
    containerBuilder.RegisterModule(new DependencyInjectionModule());
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    // Swagger UI for all versions
    var provider =
        app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
    app.UseSwaggerUI(options =>
    {
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant());
        }
    });

    app.MapScalarApiReference();
    app.MapControllers();
    app.UseDeveloperExceptionPage();
}

app.UseCors("AllowAllOrigins");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.Run();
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
// builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Import JWT Bearer token. Example: \"Bearer {token}\""
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

// VersionApi
builder.Services.AddVersionedSwagger(ApiVersionConstants.Current);
// Conventions
builder.Services.AddControllers().AddCustomConventions(); 

// DbContext
builder.Services
    .AddDbContext<EfDataContext>(
        option => option.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));

// Jwt
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();
var key = Encoding.UTF8.GetBytes(jwtSettings.Secret);

// Minio
builder.Services.Configure<MinioSettings>(
    builder.Configuration.GetSection("Minio"));

// Authentication & Authorization
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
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
    app.UseDeveloperExceptionPage();
}

app.UseRouting();
app.UseCors("AllowAllOrigins");
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.MapControllers();
app.Run();

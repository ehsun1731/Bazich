using BGame.Infrastructure.Messaging.Consumers;
using BGame.RestApi.BackgroundJobs;
using BGame.RestApi.Config.Api;
using BGame.RestApi.Config.Auth;
using BGame.RestApi.Config.Cors;
using BGame.RestApi.Config.Database;
using BGame.RestApi.Config.Di;
using BGame.RestApi.Config.Jwt;
using BGame.RestApi.Config.Pipeline;
using BGame.RestApi.Config.Storage;
using BGame.RestApi.Config.Swagger;
using BGame.RestApi.Config.Versioning;
using MassTransit;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddJwtSwaggerSecurity();
});
builder.Services.AddVersionedSwagger(ApiVersionConstants.Current);// VersionApi
builder.Services.AddControllers().AddCustomConventions(); // Base Api name Conventions
builder.Services.AddAppSqlDatabase(builder.Configuration);// DbContext
builder.Services.AddJwt(builder.Configuration); // Jwt & Authentication
builder.Services.AddMinioSettings(builder.Configuration); // Minio
builder.Services.AddAppAuthorization(); // Auth
builder.Services.AddAppCors(); // CORS
builder.Host.UseAutofacDI(); // Autofac
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<AuthCleanupConsumer>();
    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ReceiveEndpoint("auth-cleanup-queue", e =>
        {
            e.ConfigureConsumer<AuthCleanupConsumer>(context);
        });
    });
});

builder.Services.AddHostedService<AuthCleanupScheduler>();

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   app.UseDevelopmentPipeline();
   app.MapScalarApiReference();
   app.UseDeveloperExceptionPage();
}
app.UseRouting();
app.UseCors(CorsExtensions.GetAllowAllPolicyName());
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.MapControllers();
app.Run();

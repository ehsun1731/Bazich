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
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();
builder.Services.AddSwaggerGen(option =>
{
    option.AddJwtSwaggerSecurity();
});
// VersionApi
builder.Services.AddVersionedSwagger(ApiVersionConstants.Current);
// Base Api name Conventions
builder.Services.AddControllers().AddCustomConventions(); 
// DbContext
builder.Services.AddAppSqlDatabase(builder.Configuration);
// Jwt & Authentication
builder.Services.AddJwt(builder.Configuration);
// Minio
builder.Services.AddMinioSettings(builder.Configuration);
// Auth
builder.Services.AddAppAuthorization();
// CORS
builder.Services.AddAppCors();
// Autofac
builder.Host.UseAutofacDI();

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

using BGame.RestApi.Config.Api;
using BGame.RestApi.Config.Auth;
using BGame.RestApi.Config.ClientIp.Middlewares;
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
app.UseForwardedHeaders(); // برای IP واقعی پشت پروکسی
app.UseMiddleware<RequireClientIpMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.UseStaticFiles();
app.UseHttpsRedirection();

app.MapControllers();
app.Run();

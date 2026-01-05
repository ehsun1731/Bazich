namespace BGame.RestApi.Config.ClientIp.Middlewares;

public class RequireClientIpMiddleware
{
    private readonly RequestDelegate _next;

    public RequireClientIpMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        if (context.Connection.RemoteIpAddress is null)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Client IP not detected");
            return;
        }

        await _next(context);
    }
}
namespace BGame.RestApi.Config.Auth;

public static class AuthorizationExtensions
{
    public static IServiceCollection AddAppAuthorization(
        this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("Admin",
                policy => policy.RequireClaim("admin", "true"));

            options.AddPolicy("Gamenet",
                policy => policy.RequireAssertion(ctx =>
                    ctx.User.HasClaim(c => c.Type == "gamenet" && c.Value == "true")));

            options.AddPolicy("Gamer",
                policy => policy.RequireAssertion(ctx =>
                    ctx.User.HasClaim(c => c.Type == "gamer" && c.Value == "true")));

            options.AddPolicy("Staff",
                policy => policy.RequireAssertion(ctx =>
                    ctx.User.HasClaim(c => c.Type == "staff" && c.Value == "true")));
        });

        return services;
    }
}
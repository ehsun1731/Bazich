using BGame.Services.Common.Interfaces.identity;

namespace BGame.Infrastructure.Identity;

public class IdentityService : Services.Common.Interfaces.identity.IdentityService
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
    }
}
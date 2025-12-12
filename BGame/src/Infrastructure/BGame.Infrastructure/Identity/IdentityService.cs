using BGame.Services.Common.Interfaces.identity;

namespace BGame.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    public string HashString(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 13);
    }

    public bool VerifyString(string providedPassword, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
    }
}
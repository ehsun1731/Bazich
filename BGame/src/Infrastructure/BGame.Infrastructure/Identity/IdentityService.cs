using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.identity.Exceptions;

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

    public void VerifyPassword(string hashedPassword, string password)
    {
        var verified = BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        StopIfPasswordIsNotMatch(verified);
    }

    private void StopIfPasswordIsNotMatch(bool verified)
        => _ = !verified
            ? throw new InvalidUsernameOrPasswordException()
            : true;
}
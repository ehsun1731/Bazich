namespace BGame.Services.Common.Interfaces.identity;

public interface IdentityService 
{
    string HashPassword(string password);
    bool  VerifyPassword(string hashedPassword, string providedPassword);
}
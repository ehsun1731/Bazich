namespace BGame.Services.Common.Interfaces.identity;

public interface IIdentityService 
{
    string HashString(string password);
    bool  VerifyString(string hashedPassword, string providedPassword);
    void VerifyPassword(string hashedPassword, string password);
}
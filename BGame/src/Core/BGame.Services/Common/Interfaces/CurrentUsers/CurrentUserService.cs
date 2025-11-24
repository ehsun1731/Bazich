using BGame.Contracts;

namespace BGame.Services.Common.Interfaces.CurrentUsers;

public interface CurrentUserService : IService
{
    string? UserId { get; }
    List<string> Roles { get; }
}
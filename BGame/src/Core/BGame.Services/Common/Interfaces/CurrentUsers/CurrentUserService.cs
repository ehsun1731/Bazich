using BGame.Contracts;

namespace BGame.Services.Common.Interfaces.CurrentUsers;

public interface CurrentUserService : IService
{
    string? UserId { get; }
    public long? GamenetId { get; }
    List<string> Roles { get; }
}
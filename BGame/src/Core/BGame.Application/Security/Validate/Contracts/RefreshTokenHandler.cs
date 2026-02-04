using BGame.Application.Security.Validate.Contracts.Commands;

namespace BGame.Application.Security.Validate.Contracts;

public interface RefreshTokenHandler : IService
{
    Task<RefreshTokenResultCommand> Handle(RefreshTokenRequestCommand command,
        string ip);
}
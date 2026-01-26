using BGame.Application.Security.Validate.Contracts.Commands;

namespace BGame.Application.Security.Validate.Contracts;

public interface RevokeHandler : IService
{
    Task<RevokeResultCommand> Handle(RevokeRequestCommand command,
        string ip);
}
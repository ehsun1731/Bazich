using BGame.Application.Auth.LoginGamer.Contracts.Commands;

namespace BGame.Application.Auth.LoginGamer.Contracts;

public interface LoginGamerHandler : IService
{
    Task<GamerLoginResultCommand> Handle(GamerLoginRequestCommand dto, string ip);
}
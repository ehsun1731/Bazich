using BGame.Application.Auth.LoginGamenet.Contracts.Commands;

namespace BGame.Application.Auth.LoginGamenet.Contracts;

public interface LoginGamenetHandler : IService
{
    Task<GamenetLoginResultCommand> Handle(GamenetLoginRequestCommand dto, string ip);
}
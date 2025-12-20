using BGame.Application.Auth.LoginGamenet.Contracts.Commands;

namespace BGame.Application.Auth.LoginGamenet.Contracts;

public interface LoginGamenetHandler
{
    Task<GamenetLoginResultCommand> Handle(GamenetLoginRequestCommand dto, string ip);
}
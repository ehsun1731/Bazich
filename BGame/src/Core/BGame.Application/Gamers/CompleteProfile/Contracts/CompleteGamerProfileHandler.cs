using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;
using BGame.Application.Gamers.CompleteProfile.Contracts.Command;

namespace BGame.Application.Gamers.CompleteProfile.Contracts;

public interface CompleteGamerProfileHandler : IService
{
    Task Handle(string userId, CompleteGamenetProfileHandlerCommand command);
}
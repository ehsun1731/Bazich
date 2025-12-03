using BGame.Application.Gamenet.CompleteProfile.Contracts.Command;

namespace BGame.Application.Gamenet.CompleteProfile.Contracts;

public interface CompleteGamenetProfileHandler : IService
{
    Task Handle(string userId, CompleteGamenetProfileHandlerCommand command);
}
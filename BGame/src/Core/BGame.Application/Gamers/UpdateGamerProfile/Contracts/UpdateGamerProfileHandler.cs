using BGame.Application.Gamers.UpdateGamerProfile.Contracts.Commands;

namespace BGame.Application.Gamers.UpdateGamerProfile.Contracts;

public interface UpdateGamerProfileHandler : IService
{
    Task Handle(string userId, UpdateGamerProfileCommand command);
}
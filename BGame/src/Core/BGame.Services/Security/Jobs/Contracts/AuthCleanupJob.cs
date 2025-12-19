using BGame.Contracts;

namespace BGame.Services.Security.Jobs.Contracts;

public interface AuthCleanupJob : IService
{
    Task Execute();
}
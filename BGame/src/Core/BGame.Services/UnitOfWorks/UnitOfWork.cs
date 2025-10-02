using BGame.Contracts;

namespace BGame.Services.UnitOfWorks;

public interface UnitOfWork : IRepository
{
    Task Save();
    Task Begin();
    Task Commit();
    Task Rollback();
}
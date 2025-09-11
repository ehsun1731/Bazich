using BGame.Contracts;

namespace BGame.Services.UnitOfWorks;

public interface IUnitOfWork : IRepository
{
    Task Save();
    Task Begin();
    Task Commit();
    Task Rollback();
}
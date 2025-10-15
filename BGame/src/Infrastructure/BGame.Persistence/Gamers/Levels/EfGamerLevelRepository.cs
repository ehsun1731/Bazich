using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Levels.Contracts;

namespace BGame.Persistence.Gamers.Levels;

public class EfGamerLevelRepository (
    EfDataContext context)
    : GamerLevelRepository
{
    
}
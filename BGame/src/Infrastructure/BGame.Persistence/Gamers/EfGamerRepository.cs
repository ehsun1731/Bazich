using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Contracts;

namespace BGame.Persistence.Gamers;

public class EfGamerRepository (
    EfDataContext context)
    : GamerRepository
{
    
}
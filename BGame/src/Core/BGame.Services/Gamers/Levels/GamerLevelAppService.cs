using BGame.Services.Gamers.Levels.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Gamers.Levels;

public class GamerLevelAppService(
    GamerLevelService service,
    GamerLevelRepository repository,
    UnitOfWork unitOfWork)
    : GamerLevelService
{
}
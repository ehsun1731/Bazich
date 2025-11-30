using BGame.Entities.Gamers;
using BGame.Entities.Games;
using BGame.Entities.Games.Platforms;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamers.Queries;

public class EfGetGamerProfileQuery(EfDataContext context) : GetGamerProfileQuery
{
    public async Task<GetGamerProfileDto> Execute(string userId)
    {
        var query = await (from user in context.Set<User>()
                where user.Id == userId && !user.IsDeleted
                join gamer in context.Set<Gamer>()
                    on user.Id equals gamer.UserId
                where !gamer.IsDeleted && gamer.IsActive
                join platform in context.Set<Platform>()
                    on gamer.Platforms.First().Id equals platform.Id
                select new GetGamerProfileDto()
                {
                   // TimePlay = gamer.TimePlay
                    Avatar = gamer.Avatar,
                    Nickname = gamer.NickName,
                    Username = user.Username,
                    CreatedAt = user.CreatedAt,
                    Platform = new GetPlatformDto()
                    {
                        Id = platform.Id,
                        Title = platform.Title,
                        Image = platform.Media,
                    },
                    Level = new LevelDto()
                    {
                        Level = 
                    }

                }

            ).FirstOrDefaultAsync();
    }
}
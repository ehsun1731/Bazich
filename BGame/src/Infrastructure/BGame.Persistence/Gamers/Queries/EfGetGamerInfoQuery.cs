using BGame.Entities.Gamers;
using BGame.Entities.Locations.Cities;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Gamers.Queries;

public class EfGetGamerInfoQuery(
    EfDataContext context) : GetGamerInfoQuery
{
    public async Task<GetGamerInfoQueryDto?> Execute(string userId)
    {
        var query = await (from user in context.Set<User>()
            where user.Id == userId && !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted 
            join city in context.Set<City>()
                on gamer.CityId equals city.Id
            select new GetGamerInfoQueryDto()
            {
                Username = user.Username,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Avatar = user.Avatar,
                NickName = gamer.NickName,
                PlatformId = gamer.Platforms.First().PlatformId,
                City = new GetCityDto()
                {
                    Id = city.Id,
                    Title = city.Name
                }
            }).FirstOrDefaultAsync();
        
        return query;
    }
}
using BGame.Entities.Gamers;
using BGame.Entities.Locations.Cities;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Gamers.Contracts.DTOs.Response;
using BGame.Services.Gamers.Contracts.Queries;

namespace BGame.Persistence.Gamers.Queries;

public class EfGetGamerInfoQuery(
    EfDataContext context) : GetGamerInfoQuery
{
    public Task<GetGamerInfoDto> GetGamerInfoQuery(string userId)
    {
        var query = (from user in context.Set<User>()
                where user.Id == userId && !user.IsDeleted
                    join gamer in context.Set<Gamer>()
                        on user.Id equals gamer.UserId
                        where !gamer.IsDeleted
                join city in context.Set<City>()
                    on gamer.CityId equals city.Id
                            select new GetGamerInfoDto()
                            {
                                UserName = user.Username,
                                FirstName = user.FirstName,
                                LastName = user.LastName,
                                Email = user.Email,
                                PhoneNumber = user.PhoneNumber,
                                Avatar = gamer.Avatar,
                                NickName = gamer.NickName,
                                PlatformId = gamer.Platforms.First()
                                City = new City()
                                {
                                    Id = gamer.CityId,
                                    Name = city.Name,
                                }
                                
                            })
    }
}
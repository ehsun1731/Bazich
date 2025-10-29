using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamerUserNameExistsQuery(EfDataContext context) : DoesGamerUserNameExistsQuery
{
    public async Task<DoesGamerUserNameExistsQueryDto> Execute(string username)
    {
        var exists = await (
            from user in context.Set<User>()
            where
                user.Username == username &&
                !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();
        
        return new DoesGamerUserNameExistsQueryDto()
        {
            IsExists = exists
        };
    }
}
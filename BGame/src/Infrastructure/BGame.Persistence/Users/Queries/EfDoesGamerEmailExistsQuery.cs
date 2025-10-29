using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamerEmailExistsQuery(EfDataContext context) : DoesGamerEmailExistsQuery
{
    public async Task<DoesGamerEmailExistsQueryDto> Execute(string email)
    {
        var exists = await (
            from user in context.Set<User>()
            where
                user.Email == email &&
                !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();

        return new DoesGamerEmailExistsQueryDto()
        {
            IsExists = exists
        };
    }
}
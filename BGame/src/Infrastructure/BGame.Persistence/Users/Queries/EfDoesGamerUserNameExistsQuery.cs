using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamerUserNameExistsQuery(EfDataContext context) : DoesGamerUserNameExistsQuery
{
    public async Task<DoesGamerUserNameExistsDto> Execute(string username)
    {
        return new DoesGamerUserNameExistsDto()
        {
            IsExists = await (
                from user in context.Set<User>()
                where
                    user.Username == username &&
                    !user.IsDeleted
                join gamer in context.Set<Gamer>()
                    on user.Id equals gamer.UserId into gamerGroup
                from gamer in gamerGroup.DefaultIfEmpty()
                where !gamer.IsDeleted
                select new
                {
                    user.Username,
                }).AnyAsync()
        };
    }
}
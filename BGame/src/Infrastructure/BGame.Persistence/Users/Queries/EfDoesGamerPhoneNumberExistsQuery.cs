using BGame.Entities.Gamers;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamerPhoneNumberExistsQuery(EfDataContext context) : DoesGamerPhoneNumberExistsQuery
{
    public async Task<DoesGamerPhoneNumberExistsQueryDto> Execute(
        string phoneNumber)
    {
        var exists = await (
            from user in context.Set<User>()
            where
                user.PhoneNumber == phoneNumber &&
                !user.IsDeleted
            join gamer in context.Set<Gamer>()
                on user.Id equals gamer.UserId
            where !gamer.IsDeleted
            select user
        ).AnyAsync();

        return new DoesGamerPhoneNumberExistsQueryDto()
        {
            IsExists = exists
        };
    }
}
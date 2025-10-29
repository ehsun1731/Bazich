using BGame.Entities.Gamenets;
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamenetNationalCodeExistsQuery(
    EfDataContext context)
    : DoesGamenetNationalCodeExistsQuery
{
    public async Task<DoesGamenetNationalCodeExistsQueryDto> Execute(
        string nationalCode)
    {
        var exists = await (
                from user in context.Set<User>()
                where user.NationalCode == nationalCode
                      && !user.IsDeleted
                join gamenet in context.Set<Gamenet>()
                    on user.Id equals gamenet.UserId
                where !gamenet.IsDeleted
                select user
            )
            .AnyAsync();

        return new DoesGamenetNationalCodeExistsQueryDto()
        {
            IsExists = exists
        };
    }
}
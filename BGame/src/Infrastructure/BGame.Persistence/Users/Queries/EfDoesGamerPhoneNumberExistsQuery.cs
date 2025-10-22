using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamerPhoneNumberExistsQuery
    (EfDataContext context): DoesGamerPhoneNumberExistsQuery
{
    public async Task<DoesGamerPhoneNumberExistsDto> Execute(string phoneNumber)
    {
        return new DoesGamerPhoneNumberExistsDto
        {
            IsExists = await context.Set<User>()
                .Where(predicate: u => u.IsDeleted == false)
                .AnyAsync(predicate: u => u.PhoneNumber == phoneNumber)


        };

    }
}
using BGame.Entities.Users;
using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;
using Microsoft.EntityFrameworkCore;

namespace BGame.Persistence.Users.Queries;

public class EfGetUserProfileCompletedQuery (
    EfDataContext context) 
    : GetUserProfileCompletedQuery
{
    public async Task<GetUserProfileCompletedQueryDto> Execute(string userId)
    {
        var completed = await context.Set<User>()
            .AnyAsync(_ => _.Id == userId && _.IsComplete && !_.IsDeleted);

        return new GetUserProfileCompletedQueryDto()
        {
            Completed = completed
        };
    }
}
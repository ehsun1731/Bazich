using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface GetUserProfileCompletedQuery : IRepository
{
    Task<GetUserProfileCompletedQueryDto> Execute(string userId);
}
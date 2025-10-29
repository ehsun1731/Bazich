using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamenetUsernameExistsQuery : IQuery
{
    Task<DoesGamenetUsernameExistsQueryDto> Execute(string username);
}
using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamenetEmailExistsQuery : IQuery
{
    Task<DoesGamenetEmailExistsQueryDto> Execute(string email);
}
using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamerEmailExistsQuery : IQuery
{
    Task <DoesGamerEmailExistsQueryDto> Execute(string email);
}
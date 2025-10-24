using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamenetNationalCodeExistsQuery : IQuery
{
    Task<DoesGamenetNationalCodeExistsQueryDto> Execute(string nationalCode);
}
using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamenetNationalCodeExistsQuery : IRepository
{
    Task<DoesGamenetNationalCodeExistsQueryDto> Execute(string nationalCode);
}
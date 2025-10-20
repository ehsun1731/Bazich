using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.DTOs.Query;
using BGame.Services.Users.Contracts.Queries;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamenetNationalCodeExistsQuery(
    EfDataContext context)
    : DoesGamenetNationalCodeExistsQuery
{
    public Task<DoesGamenetNationalCodeExistsQueryDto> Execute(string nationalCode)
    {
        throw new NotImplementedException();
    }
}
using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamenetPhoneNumberExistsQuery : IQuery
{
    Task<DoesGamenetPhoneNumberExistsQueryDto> Execute(string phoneNumber);
}
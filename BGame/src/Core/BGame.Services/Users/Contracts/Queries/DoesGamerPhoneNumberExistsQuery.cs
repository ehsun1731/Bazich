using BGame.Contracts;
using BGame.Services.Users.Contracts.DTOs.Query;

namespace BGame.Services.Users.Contracts.Queries;

public interface DoesGamerPhoneNumberExistsQuery : IQuery
{
    Task <DoesGamerPhoneNumberExistsQueryDto> Execute (string phoneNumber);
}
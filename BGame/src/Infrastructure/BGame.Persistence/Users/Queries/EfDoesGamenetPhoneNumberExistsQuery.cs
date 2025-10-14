using BGame.Persistence.DataContext;
using BGame.Services.Users.Contracts.Queries;

namespace BGame.Persistence.Users.Queries;

public class EfDoesGamenetPhoneNumberExistsQuery(
    EfDataContext context)
    : DoesGamenetPhoneNumberExistsQuery
{
    
}
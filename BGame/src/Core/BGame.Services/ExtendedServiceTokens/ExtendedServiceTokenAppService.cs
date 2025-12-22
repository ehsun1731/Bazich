using BGame.Services.ExtendedServices.Contracts;
using BGame.Services.ExtendedServiceTokens.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.ExtendedServiceTokens;

public class ExtendedServiceTokenAppService (
    ExtendedServiceTokenService service,
    ExtendedServiceTokenRepository repository,
    UnitOfWork unitOfWork) 
: ExtendedServiceTokenService
{
    
}
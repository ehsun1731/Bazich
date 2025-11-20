using BGame.Services.ExtendedServices.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.ExtendedServices;

public class ExtendedServiceTokenAppService (
    ExtendedServiceTokenService service,
    ExtendedServiceTokenRepository repository,
    UnitOfWork unitOfWork) 
: ExtendedServiceTokenService
{
    
}
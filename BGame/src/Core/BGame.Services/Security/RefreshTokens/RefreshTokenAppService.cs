using BGame.Entities.Security.RefreshTokens;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Security.RefreshTokens;

public class RefreshTokenAppService (
    UnitOfWork unitOfWork,
    RefreshTokenRepository repository)
    : RefreshTokenService
{
  
}
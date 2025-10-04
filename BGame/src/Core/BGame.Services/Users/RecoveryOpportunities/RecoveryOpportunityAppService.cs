using BGame.Services.UnitOfWorks;
using BGame.Services.Users.RecoveryOpportunities.Contracts;

namespace BGame.Services.Users.RecoveryOpportunities;

public class RecoveryOpportunityAppService (
    UnitOfWork unitOfWorks,
    RecoveryOpportunityRepository repository)
    : RecoveryOpportunityService
{
   
}
using BGame.Persistence.DataContext;
using BGame.Services.Users.RecoveryOpportunities.Contracts;

namespace BGame.Persistence.Users.RecoveryOpportunities;

public class EfRecoveryOpportunityRepository (
    EfDataContext context)
    : RecoveryOpportunityRepository
{
    
}
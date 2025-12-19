using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.Jobs.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Security.Jobs;

public class AuthCleanupJobAppService(
    UnitOfWork unitOfWork,
    DateTimeService dateTimeService,
    RefreshTokenRepository refreshTokenRepository,
    UserSessionsRepository userSessionsRepository)
    : AuthCleanupJob
{
    public async Task Execute()
    {
        await CleanupRefreshTokens();
        await CleanupUserSessions();
        await unitOfWork.Save();
    }

    private async Task CleanupRefreshTokens()
    {
        var tokens = await refreshTokenRepository
            .FindExpiredOrRevoked(dateTimeService.Now());

        if (!tokens.Any())
            return;

        refreshTokenRepository.RemoveRange(tokens);
    }

    private async Task CleanupUserSessions()
    {
        var sessions = await userSessionsRepository
            .FindExpiredOrRevoked(dateTimeService.Now());

        if (!sessions.Any())
            return;

        userSessionsRepository.RemoveRange(sessions);
    }
}
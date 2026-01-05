using BGame.Entities.Security.UserSessions;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Exceptions;
using BGame.Services.UnitOfWorks;

namespace BGame.Services.Security.UserSessions;

public class UserSessionAppService(
    UnitOfWork  unitOfWork,
    DateTimeService  dateTimeService,
    UserSessionsRepository repository,
    UserDeviceRepository   userDeviceRepository) 
    : UserSessionService
{
    public async Task Add(long userDeviceId, AddUserSessionDto dto)
    {
        await StopIfUserDeviceNotFound(userDeviceId);

        var session = new UserSession()
        {
            DeviceId = userDeviceId,
            CreatedAt = dateTimeService.Now(),
            ExpiresAt = dto.ExpiresAt,
            AccessTokenJti = dto.Jit
        };
        
        repository.Add(session);
        await unitOfWork.Save();
    }

    public async Task Revoke(long id, string? reason)
    {
        var session = await repository.FindById(id);
        StopIfUserSessionNotFound(session);
        StopIfUserSessionAlreadyRevoked(session!.IsRevoked);
        
        session.RevokedAt=dateTimeService.Now();
        session.RevokedReason = reason;
        session.IsRevoked = true;

        await unitOfWork.Save();
    }

    public async Task RevokeAllWithDeviceId(long userDeviceId, string? reason)
    {
        await StopIfUserDeviceNotFound(userDeviceId);
        var userSessions =
            await repository.FindAllActiveSessionsWithDeviceId(userDeviceId);
        StopIfAllSessionsAlreadyRevoked(userSessions);
        
        userSessions.ForEach(_ =>
        {
            _.IsRevoked = true;
            _.RevokedAt = dateTimeService.Now();
            _.RevokedReason = reason;
        });

        await unitOfWork.Save();
    }

    private void StopIfAllSessionsAlreadyRevoked(
        List<UserSession> userSessions)
        => _ = !userSessions.Any()
            ? throw new AllUserSessionsAlreadyRevokedException()
            : true;

    private void StopIfUserSessionAlreadyRevoked(bool isRevoked)
        => _ = isRevoked
            ? throw new UserSessionAlreadyRevokedException()
            : true;

    private void StopIfUserSessionNotFound(UserSession? session)
        => _ = session is null
            ? throw new UserSessionNotFoundException()
            : true;

    private async Task StopIfUserDeviceNotFound(long userDeviceId)
        => _ = !await userDeviceRepository.ActiveIdExists(userDeviceId)
            ? throw new ActiveUserDeviceNotFoundException()
            : true;
}
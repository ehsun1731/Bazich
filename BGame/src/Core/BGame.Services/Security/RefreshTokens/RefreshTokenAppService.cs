using BGame.Entities.Security.RefreshTokens;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;
using BGame.Services.Security.RefreshTokens.Exceptions;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Exceptions;
using BGame.Services.Security.UserSessions.Exceptions;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Exceptions;

namespace BGame.Services.Security.RefreshTokens;

public class RefreshTokenAppService (
    UnitOfWork unitOfWork,
    DateTimeService dateTimeService,
    IIdentityService identityService,
    RefreshTokenRepository repository,
    UserDeviceRepository  userDeviceRepository,
    UserRepository  userRepository
    )
    : RefreshTokenService
{
    public async Task Add(long userDeviceId, AddRefreshTokenDto dto)
    {
        await StopIfActiveUserDeviceNotFound(userDeviceId);
        
        var refreshToken = new RefreshToken()
        {
            DeviceId = userDeviceId,
            TokenHashed = identityService.HashString(dto.Token),
            CreatedByIp = dto.CreatedByIp,
            CreatedAt = dateTimeService.Now(),
            ExpiresAt = dto.ExpiresAt,
        };
        
        repository.Add(refreshToken);
        await unitOfWork.Save();
    }

    public async Task<ValidateRefreshTokenResultDto> Validate(
        string plainToken, string deviceId)
    {
        var hashed = identityService.HashString(plainToken);
        var validateDataDto =
            await repository.GetValidateDataByTokenHash(hashed);
        await StopIfRefreshTokenNotFoundByHashedToken(hashed);
        StopIfRefreshTokenExpired(validateDataDto!.ExpiresAt);
        StopIfRefreshTokenRevoked(validateDataDto.RevokeAt);
       var userDeviceId = await userDeviceRepository.GetIdByDeviceId(deviceId);
       StopIfDeviceNotFound(userDeviceId);
        StopIfRefreshTokenIsNotMatchWitDeviceId(
            validateDataDto.DeviceId,
            userDeviceId);
        await StopIfUserBlocked(userDeviceId);
        await StopIfUserDeviceBlocked(userDeviceId);

        var baseUserInfo =
            await userRepository.GetUserBasicInfo(validateDataDto.UserId);
        return new ValidateRefreshTokenResultDto()
        {
            UserId = baseUserInfo!.Id,
            Username = baseUserInfo.Username,
            PhoneNumber = baseUserInfo.PhoneNumber,
            FirstName = baseUserInfo.FirstName,
            LastName = baseUserInfo.LastName,
            Email = baseUserInfo.Email,
            Roles = baseUserInfo.Roles,
            RefreshTokenId =  validateDataDto.RefreshTokenId
        };
    }

    
    

    public async Task Revoke(long id, RevokeRefreshTokenDto dto)
    {
        var refreshToken = await repository.FindById(id);
        StopIfRefreshTokenNotFound(refreshToken);
        StopIfRefreshTokenRevoked(refreshToken!.RevokedAt);

        refreshToken.RevokedAt = dateTimeService.Now();
        refreshToken.RevokedByIp = dto.RevokedByIp;
        refreshToken.RevokedReason = dto.Reason;

        await unitOfWork.Save();
    }

    public async Task RevokeAllForDevice(long userDeviceId,
        RevokeAllForDeviceDto dto)
    {
        await StopIfActiveUserDeviceNotFound(userDeviceId);
        var tokens = await repository.FindAllForDevice(userDeviceId);
        StopIfAllRefreshTokensAlreadyRevoked(tokens);

        tokens.ForEach(_ =>
        {
            _.RevokedAt = dateTimeService.Now();
            _.RevokedByIp = dto.RevokedByIp;
            _.RevokedReason = dto.Reason;
        });

        await unitOfWork.Save();
    }

    private void StopIfAllRefreshTokensAlreadyRevoked(
        List<RefreshToken> tokens)
        => _ = !tokens.Any()
            ? throw new AllRefreshTokensAlreadyRevokedException()
            : true;

    private void StopIfRefreshTokenIsNotMatchWitDeviceId(
        long refreshTokenDeviceId, long userDeviceId)
        => _ = refreshTokenDeviceId != userDeviceId
            ? throw new RefreshTokenInvalidDeviceException()
            : true;

    private void StopIfRefreshTokenRevoked(DateTime? refreshTokenRevokedAt)
        => _ = refreshTokenRevokedAt is not null
            ? throw new RefreshTokenRevokedException()
            : true;

    private void StopIfRefreshTokenExpired(DateTime expiresAt)
        => _ = expiresAt <= dateTimeService.Now()
            ? throw new RefreshTokenExpiredException()
            : true;

    private void StopIfRefreshTokenNotFound(RefreshToken? refreshToken)
        => _ = refreshToken is null
            ? throw new RefreshTokenNotFoundException()
            : true;

    private async Task StopIfActiveUserDeviceNotFound(long userDeviceId)
        => _ = !await userDeviceRepository.ActiveIdExists(userDeviceId)
            ? throw new ActiveUserDeviceNotFoundException()
            : true;
    private async Task StopIfRefreshTokenNotFoundByHashedToken(string plainToken)
        => _ = !await repository.ExistsByPlainToken(plainToken)
            ? throw new RefreshTokenNotFoundException()
            :true;
    

    private async Task StopIfUserDeviceBlocked(long userDeviceId)
        => _ = await userDeviceRepository.IdBlocked(userDeviceId)
            ? throw new UserDeviceBlockedException()
            : true;
    private async Task StopIfUserBlocked(long userDeviceId)
        => _ = await userDeviceRepository.UserBlockedById(userDeviceId)
            ? throw new UserBlockedException()
            : true;
    private void StopIfDeviceNotFound(long userDeviceId)
    => _ = userDeviceId is 0
    ? throw new DeviceNotFoundException()
    : true;
}
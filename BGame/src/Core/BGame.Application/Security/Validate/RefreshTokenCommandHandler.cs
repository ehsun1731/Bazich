using BGame.Application.Security.Validate.Contracts;
using BGame.Application.Security.Validate.Contracts.Commands;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;

namespace BGame.Application.Security.Validate;

public class RefreshTokenCommandHandler(
    UnitOfWork unitOfWork,
    RefreshTokenService refreshTokenService,
    UserDeviceService userDeviceService,
    UserSessionService userSessionService,
    ITokenService tokenService
) : RefreshTokenHandler
{
    public async Task<RefreshTokenResultCommand> Handle(
        RefreshTokenRequestCommand cmd, string ip)
    {
        await unitOfWork.Begin();
        try
        {
            var validateRefreshTokenResult =
                await refreshTokenService.Validate(
                    cmd.PlainToken,
                    cmd.DeviceId);

            var revokeDto = new RevokeRefreshTokenDto()
            {
                Reason = cmd.Reason,
                RevokedByIp = cmd.RevokedByIp,
            };
           await refreshTokenService.Revoke(
                validateRefreshTokenResult.RefreshTokenId, revokeDto);

            var userDeviceId = await userDeviceService.RegisterOrUpdate(
                validateRefreshTokenResult.UserId, new RegisterUserDeviceDto()
                {
                    DeviceId = cmd.DeviceId,
                    DeviceName = cmd.DeviceName,
                    OsVersion = cmd.OsVersion,
                    AppVersion = cmd.AppVersion
                });

            var accessTokenResult =
                tokenService.CreateAccessToken(Map(validateRefreshTokenResult),
                    userDeviceId);

            var refreshTokenPlain = tokenService.CreateRefreshToken();

            await refreshTokenService.Add(
                userDeviceId, new AddRefreshTokenDto()
                {
                    Token = refreshTokenPlain,
                    CreatedByIp = ip,
                    ExpiresAt = DateTime.UtcNow.AddDays(30)
                });

            await userSessionService.Add(
                userDeviceId, new AddUserSessionDto()
                {
                    Jit = accessTokenResult.Jit,
                    ExpiresAt = DateTime.UtcNow.AddHours(8)
                });

            await unitOfWork.Commit();

            return new RefreshTokenResultCommand()
            {
                Id = validateRefreshTokenResult.UserId!,
                Username = validateRefreshTokenResult.Username!,
                FirstName = validateRefreshTokenResult.FirstName,
                LastName = validateRefreshTokenResult.LastName,
                PhoneNumber = validateRefreshTokenResult.PhoneNumber,
                Email = validateRefreshTokenResult.Email,
                Roles = validateRefreshTokenResult.Roles,
                AccessToken = accessTokenResult.AccessToken,
                RefreshToken = refreshTokenPlain
            };
        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    private BaseUserInformationDto Map(
        ValidateRefreshTokenResultDto dto)
        => new()
        {
            Id = dto.UserId,
            Username = dto.Username,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email,
            Roles = dto.Roles
        };
}
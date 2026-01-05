using BGame.Application.Auth.LoginGamer.Contracts;
using BGame.Application.Auth.LoginGamer.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;

namespace BGame.Application.Auth.LoginGamer;

public class LoginGamerCommandHandler(
    UnitOfWork unitOfWork,
    UserService userService,
    IIdentityService identityService,
    UserDeviceService userDeviceService,
    UserSessionService userSessionService,
    RefreshTokenService refreshTokenService,
    ITokenService tokenService)
    : LoginGamerHandler
{
    public async Task<GamerLoginResultCommand> Handle(GamerLoginRequestCommand dto, string ip)
    {

        await unitOfWork.Begin();
        try
        {
     var userBasicInfo =
                await userService.CreateGamerBasicInfoWithHashedPassword(
                    dto.Username, dto.Password);
    
            identityService.VerifyPassword(
                userBasicInfo.HashedPassword, dto.Password);
    
            var userDeviceId = await userDeviceService.RegisterOrUpdate(
                userBasicInfo.Id, new RegisterUserDeviceDto()
                {
                    DeviceId = dto.DeviceId,
                    DeviceName = dto.DeviceName,
                    OsVersion = dto.OsVersion,
                    AppVersion = dto.AppVersion
                });
    
            var accessTokenResult =
                tokenService.CreateAccessToken(Map(userBasicInfo), userDeviceId);
    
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
            
            return new GamerLoginResultCommand()
            {
                Id = userBasicInfo.Id!,
                Username = userBasicInfo.Username!,
                FirstName = userBasicInfo.FirstName,
                LastName = userBasicInfo.LastName,
                PhoneNumber = userBasicInfo.PhoneNumber,
                Email = userBasicInfo.Email,
                Roles = userBasicInfo.Roles,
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
        BaseUserInformationWithHashedPasswordDto user)
        => new()
        {
            Id = user.Id!,
            Username = user.Username!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email,
            Roles = user.Roles
        };
}
using BGame.Application.Gamenet.AddGamenet.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Gamenets.Contracts;
using BGame.Services.Gamenets.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;


namespace BGame.Application.Gamenet.AddGamenet;

public class AddGamenetCommandHandler(
    UserService userService,
    GamenetService gamenetService,
    ITokenService tokenService,
    UnitOfWork unitOfWork,
    IIdentityService identityService,
    UserDeviceService userDeviceService,
    UserSessionService userSessionService,
    RefreshTokenService refreshTokenService
) : AddGamenetHandler
{
    public async Task<AddGamenetResultCommand> Handle(AddGamenetRequestHandlerCommand cmd, string ip)
    {
        await unitOfWork.Begin();

        try
        {
            var hashedPassword = identityService.HashString(cmd.User.Password);
            var userDto = new AddGamenetUserDto()
            {
                Username = cmd.User.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.User.PhoneNumber,
                NationalCode = cmd.User.NationalCode,
                Email = cmd.User.Email,
                FirstName = cmd.User.FirstName,
                LastName = cmd.User.LastName,
            };
            var userId = await userService.AddGamenetUser(userDto);

            var gamenetDto = new AddGamenetDto
            {
                UserId = userId,
                Name = cmd.Gamenet.Name,
                Licence = cmd.Gamenet.License,
                LandLinePhone = cmd.Gamenet.LandLinePhone,
            };
            var gamenetId = await gamenetService.Add(gamenetDto);
            var userBasicInfo =
                await userService.AddGamenetRole(userId, gamenetId);
            

            var userDeviceId = await userDeviceService.RegisterOrUpdate(
                userId, new RegisterUserDeviceDto()
                {
                    DeviceId = cmd.UserDevice.DeviceId,
                    DeviceName = cmd.UserDevice.DeviceName,
                    OsVersion = cmd.UserDevice.OsVersion,
                    AppVersion = cmd.UserDevice.AppVersion
                });

            var accessTokenResult =
                tokenService.CreateAccessToken(userBasicInfo, userDeviceId);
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
            return new AddGamenetResultCommand()
            {
                Id = userBasicInfo.Id,
                Email = userBasicInfo.Email,
                FirstName = userBasicInfo.FirstName,
                LastName = userBasicInfo.LastName,
                PhoneNumber = userBasicInfo.PhoneNumber,
                Username = userBasicInfo.Username,
                Roles = userBasicInfo.Roles,
                AccessToken = accessTokenResult.AccessToken,
                RefreshToken = refreshTokenPlain,

            };

        }
        catch (Exception e)
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
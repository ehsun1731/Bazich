using BGame.Application.Gamers.AddGamer.Contracts;
using BGame.Application.Gamers.AddGamer.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Gamers.Contracts;
using BGame.Services.Gamers.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;

namespace BGame.Application.Gamers.AddGamer;

public class AddGamerCommandHandler(
    UnitOfWork unitOfWork,
    UserService userService,
    GamerService gamerService,
    ITokenService tokenService,
    IIdentityService identityService,
    UserDeviceService userDeviceService,
    UserSessionService userSessionService,
    RefreshTokenService refreshTokenService) : AddGamerHandler
{
    public async Task<AddGamerResultCommand> Handle(AddGamerRequestHandlerCommand cmd,string ip)
    {
        await unitOfWork.Begin();
        try
        {
            var hashedPassword = identityService.HashString(cmd.User.Password);
            var addUserDto = new AddGamerUserDto
            {
                Username = cmd.User.Username,
                Password = hashedPassword,
                PhoneNumber = cmd.User.PhoneNumber,
                FirstName = cmd.User.FirstName,
                LastName = cmd.User.LastName,
                Email = cmd.User.Email
            };
            var userId = await userService.AddGamerUser(addUserDto);
            var addGamerDto = new AddGamerDto
            {
                UserId = userId,
                NickName = cmd.Gamer.NickName,
                BirthDate = cmd.Gamer.BirthDate,
                Gender = cmd.Gamer.Gender,
            };
            await gamerService.Add(addGamerDto);
            
            var userBasicInfo = await userService.AddGamerRole(userId);
           
            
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
            return new AddGamerResultCommand()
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
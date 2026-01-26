using BGame.Application.Security.Validate;
using BGame.Application.Security.Validate.Contracts;
using BGame.Application.Security.Validate.Contracts.Commands;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Common.Interfaces.Security.DTOs;
using BGame.Services.Common.Tools.DateTimes;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Response;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts.DTOs.Response;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Security.RefreshTokens;
using BGame.TestTools.Security.UserDevices;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Security;

public class RevokeHandlerTest : BusinessIntegrationTest
{
    private readonly Mock<UnitOfWork> _unitOfWorkMock;
    private readonly Mock<RefreshTokenService> _refreshTokenServiceMock;
    private readonly Mock<UserDeviceService> _userDeviceServiceMock;
    private readonly Mock<UserSessionService> _userSessionServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly RevokeHandler _sut;

    public RevokeHandlerTest()
    {
        _unitOfWorkMock = new Mock<UnitOfWork>();
        _refreshTokenServiceMock = new Mock<RefreshTokenService>();
        _userDeviceServiceMock = new Mock<UserDeviceService>();
        _userSessionServiceMock = new Mock<UserSessionService>();
        _tokenServiceMock = new Mock<ITokenService>();
         _sut = new RevokeCommandHandler(
            _unitOfWorkMock .Object,
            _refreshTokenServiceMock.Object,
            _userDeviceServiceMock.Object,
            _userSessionServiceMock.Object,
            _tokenServiceMock.Object
        );
    }

    [Fact]
    public async Task Handle_should_return_refreshToken_validation_result()
    {
        var revokerIp = "127.0.0.2";
        var ip = "127.0.0.1";
        var userId = "UID123";
        var deviceId = 555L;
        var accessToken = "access-token";
        var token = "token";
        
        var userDevice = new UserDeviceBuilder()
            .WithUserId(userId)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id).Build();
            Save(refreshToken);
        var cmd = new RevokeRequestCommand()
        {
            DeviceId = "device-01",
            DeviceName = "iPhone",
            OsVersion = "iOS 17",
            AppVersion = "1.0.0",
            PlainToken = "plain-token",
            UserDeviceId = 1,
            Reason = "reason",
            RevokedByIp = revokerIp
        };
        var userInfo = new ValidateRefreshTokenResultDto()
        {
            UserId = userId,
            Username = "ghooloomi",
            PhoneNumber = "09120000000",
            FirstName = "gholam",
            LastName = "gholami",
            Email = "gholam@gmail.com",
            RefreshTokenId = refreshToken.Id,
            Roles = new List<string> { "Gamer" }
        };
        var createAccessTokenResultDto = new CreateAccessTokenResultDto()
        {
            AccessToken = accessToken,
            Jit = "jit-123"
        };
        _refreshTokenServiceMock.Setup(_ => _.Validate(
                cmd.PlainToken,
                cmd.UserDeviceId))
            .ReturnsAsync(userInfo);
       _userDeviceServiceMock.Setup(_=>_.RegisterOrUpdate(userInfo.UserId,It.Is<RegisterUserDeviceDto>(ud=>
                ud.DeviceId == cmd.DeviceId &&
                ud.DeviceName == cmd.DeviceName &&
                ud.OsVersion == cmd.OsVersion &&
                ud.AppVersion == cmd.AppVersion)))
            .ReturnsAsync(deviceId);
        _tokenServiceMock.Setup(_=>_.CreateAccessToken(It.Is<BaseUserInformationDto>(ts=>
            ts.Id == userInfo.UserId &&
            ts.Username == userInfo.Username &&
            ts.FirstName == userInfo.FirstName &&
            ts.LastName == userInfo.LastName &&
            ts.Email == userInfo.Email &&
            ts.PhoneNumber == userInfo.PhoneNumber &&
            ts.Roles.SequenceEqual(userInfo.Roles)), deviceId))
            .Returns(createAccessTokenResultDto);
        _tokenServiceMock.Setup(_ => _.CreateRefreshToken())
            .Returns(token);
        

        var result = await _sut.Handle(cmd, ip);

        result.Should().NotBeNull();
        result.AccessToken.Should().Be(accessToken);
        result.RefreshToken.Should().Be(token);
        result.Id.Should().Be(userInfo.UserId);
        result.Username.Should().Be(userInfo.Username);
        result.PhoneNumber.Should().Be(userInfo.PhoneNumber);
        result.FirstName.Should().Be(userInfo.FirstName);
        result.LastName.Should().Be(userInfo.LastName);
        result.Email.Should().Be(userInfo.Email);
        result.Roles.Should().BeEquivalentTo(userInfo.Roles);
        _unitOfWorkMock.Verify(x => x.Begin(), Times.Once);
        _refreshTokenServiceMock.Verify(_ => _.Validate(
            cmd.PlainToken,
            cmd.UserDeviceId), Times.Once);
        _refreshTokenServiceMock.Verify(_=>_.Revoke(userInfo.RefreshTokenId,
            It.Is<RevokeRefreshTokenDto>(rr=>
            rr.RevokedByIp == cmd.RevokedByIp &&
            rr.Reason == cmd.Reason)), Times.Once);
        _userDeviceServiceMock.Verify(s => s.RegisterOrUpdate(
            userId, 
            It.Is<RegisterUserDeviceDto>(_ =>
                _.DeviceId == cmd.DeviceId &&
                _.DeviceName == cmd.DeviceName &&
                _.OsVersion == cmd.OsVersion &&
                _.AppVersion == cmd.AppVersion)), Times.Once);
        _tokenServiceMock.Verify(s => s.CreateAccessToken(
            It.Is<BaseUserInformationDto>(_ =>
                _.Id == userInfo.UserId &&
                _.FirstName == userInfo.FirstName &&
                _.LastName == userInfo.LastName &&
                _.Email == userInfo.Email &&
                _.Username == userInfo.Username &&
                _.PhoneNumber == userInfo.PhoneNumber &&
                _.Roles.All(r => userInfo.Roles.Contains(r))),deviceId), Times.Once);
        _tokenServiceMock.Verify(s => s.CreateRefreshToken(),  Times.Once);
        _refreshTokenServiceMock.Verify(s => s.Add(
            deviceId, 
            It.Is<AddRefreshTokenDto>(r =>
            r.Token == token && 
            r.CreatedByIp == ip && 
            r.ExpiresAt > DateTime.UtcNow)), Times.Once);
        _userSessionServiceMock.Verify(s => s.Add(
            deviceId,It.IsAny<AddUserSessionDto>()), Times.Once);
            // It.Is<AddUserSessionDto>(us=>
            //     us.ExpiresAt == DateTime.Now.TruncateMilliseconds().AddHours(8)&& ///ehsan:q
            //     us.Jit == createAccessTokenResultDto.Jit)), Times.Once);
        _unitOfWorkMock.Verify(x => x.Commit(), Times.Once);
        _unitOfWorkMock.Verify(x => x.Rollback(), Times.Never);
    }
}
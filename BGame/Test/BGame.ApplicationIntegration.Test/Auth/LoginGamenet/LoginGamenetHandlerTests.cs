using BGame.Application.Auth.LoginGamenet;
using BGame.Application.Auth.LoginGamenet.Contracts;
using BGame.Application.Auth.LoginGamenet.Contracts.Commands;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Common.Interfaces.Security.DTOs;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;
using BGame.Services.UnitOfWorks;
using BGame.Services.Users.Contracts;
using BGame.Services.Users.Contracts.DTOs.Response;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using FluentAssertions;
using Moq;

namespace BGame.ApplicationIntegration.Test.Auth.LoginGamenet;

public class LoginGamenetHandlerTests : BusinessIntegrationTest
{
     private readonly Mock<UserService> _userServiceMock;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly Mock<UserDeviceService> _userDeviceServiceMock;
    private readonly Mock<UserSessionService> _userSessionServiceMock;
    private readonly Mock<RefreshTokenService> _refreshTokenServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly LoginGamenetHandler _sut;

    public LoginGamenetHandlerTests()
    {
        _userServiceMock = new Mock<UserService>();
        _identityServiceMock = new Mock<IIdentityService>();
        _userDeviceServiceMock = new Mock<UserDeviceService>();
        _userSessionServiceMock = new Mock<UserSessionService>();
        _refreshTokenServiceMock = new Mock<RefreshTokenService>();
        _tokenServiceMock = new Mock<ITokenService>();
        var unitOfWork = new Mock<UnitOfWork>();

        _sut = new LoginGamenetCommandHandler(
            unitOfWork.Object,
            _userServiceMock.Object,
            _identityServiceMock.Object,
            _userDeviceServiceMock.Object,
            _userSessionServiceMock.Object,
            _refreshTokenServiceMock.Object,
            _tokenServiceMock.Object);
    }

    [Fact]
    public async Task Handle_Should_Return_LoginResultCommand_With_Valid_Tokens()
    {
        // Arrange
        var dto = new GamenetLoginRequestCommand
        {
            Username = "gamer123",
            Password = "password123",
            DeviceId = "device-01",
            DeviceName = "iPhone",
            OsVersion = "iOS 17",
            AppVersion = "1.0.0"
        };
        var ip = "127.0.0.1";
        var userId = "UID123";
        var hashedPassword = "hashed-password";
        var deviceId = 555L;
        var accessToken = "access-token";
        var refreshToken = "refresh-token";
        var userInfo = new BaseUserInformationWithHashedPasswordDto
        {
            Id = userId,
            Username = dto.Username,
            PhoneNumber = "09120000000",
            FirstName = "Ali",
            LastName = "Reza",
            Email = "ali.reza@test.com",
            HashedPassword = hashedPassword,
            Roles = new List<string> { "Gamenet" }
        };
        _userServiceMock
            .Setup(s => s.CreateGamenetBasicInfoWithHashedPassword(dto.Username, dto.Password))
            .ReturnsAsync(userInfo);
        _identityServiceMock
            .Setup(s => s.VerifyPassword(userInfo.HashedPassword, dto.Password));
        _userDeviceServiceMock
            .Setup(s => s.RegisterOrUpdate(userId, It.Is<RegisterUserDeviceDto>(d =>
                d.DeviceId == dto.DeviceId &&
                d.DeviceName == dto.DeviceName &&
                d.OsVersion == dto.OsVersion &&
                d.AppVersion == dto.AppVersion)))
            .ReturnsAsync(deviceId);
        _tokenServiceMock
            .Setup(s => s.CreateAccessToken(It.Is<BaseUserInformationDto>(u =>
                u.Id == userInfo.Id &&
                u.Username == userInfo.Username &&
                u.FirstName == userInfo.FirstName &&
                u.LastName == userInfo.LastName &&
                u.Email == userInfo.Email &&
                u.PhoneNumber == userInfo.PhoneNumber &&
                u.Roles.SequenceEqual(userInfo.Roles)), deviceId))
            .Returns(new CreateAccessTokenResultDto
            {
                AccessToken = accessToken,
                Jit = "jit-123"
            });
        _tokenServiceMock
            .Setup(s => s.CreateRefreshToken())
            .Returns(refreshToken);

        // Act
        var result = await _sut.Handle(dto, ip);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be(accessToken);
        result.RefreshToken.Should().Be(refreshToken);
        result.Id.Should().Be(userInfo.Id);
        result.Username.Should().Be(userInfo.Username);
        result.PhoneNumber.Should().Be(userInfo.PhoneNumber);
        result.FirstName.Should().Be(userInfo.FirstName);
        result.LastName.Should().Be(userInfo.LastName);
        result.Email.Should().Be(userInfo.Email);
        result.Roles.Should().BeEquivalentTo(userInfo.Roles);
        _userServiceMock.Verify(s => s.CreateGamenetBasicInfoWithHashedPassword(dto.Username, dto.Password), Times.Once);
        _identityServiceMock.Verify(s => s.VerifyPassword(hashedPassword, dto.Password), Times.Once);
        _userDeviceServiceMock.Verify(s => s.RegisterOrUpdate(userId, It.IsAny<RegisterUserDeviceDto>()), Times.Once);
        _tokenServiceMock.Verify(s => s.CreateAccessToken(It.IsAny<BaseUserInformationDto>(), deviceId), Times.Once);
        _tokenServiceMock.Verify(s => s.CreateRefreshToken(), Times.Once);
        _refreshTokenServiceMock.Verify(s => s.Add(deviceId, It.Is<AddRefreshTokenDto>(r =>
            r.Token == refreshToken && r.CreatedByIp == ip && r.ExpiresAt > DateTime.UtcNow)), Times.Once);
        _userSessionServiceMock.Verify(s => s.Add(deviceId, It.IsAny<AddUserSessionDto>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Throw_UserNotFoundException_When_User_Does_Not_Exist()
    {
        // Arrange
        var dto = new GamenetLoginRequestCommand
        {
            Username = "notexist",
            Password = "pass",
            DeviceId = "dev",
            DeviceName = "device",
            OsVersion = "v1",
            AppVersion = "1.0"
        };
        var ip = "127.0.0.1";
        _userServiceMock
            .Setup(s => s.CreateGamenetBasicInfoWithHashedPassword(dto.Username, dto.Password))
            .ThrowsAsync(new UserNotFoundException());
        
        // Act
        Func<Task> act = async () => await _sut.Handle(dto, ip);

        // Assert
        await act.Should().ThrowExactlyAsync<UserNotFoundException>();
    }

    [Fact]
    public async Task Handle_Should_Throw_When_Password_Invalid()
    {
        // Arrange
        var dto = new GamenetLoginRequestCommand
        {
            Username = "gamer",
            Password = "wrongpass",
            DeviceId = "dev",
            DeviceName = "device",
            OsVersion = "v1",
            AppVersion = "1.0"
        };
        var ip = "127.0.0.1";
        var userInfo = new BaseUserInformationWithHashedPasswordDto
        {
            Id = "UID1",
            Username = dto.Username,
            HashedPassword = "hashed-pass",
            PhoneNumber = "09120000000",
            Roles = new List<string> { "Gamenet" }
        };
        _userServiceMock
            .Setup(s => s.CreateGamenetBasicInfoWithHashedPassword(dto.Username, dto.Password))
            .ReturnsAsync(userInfo);
        _identityServiceMock
            .Setup(s => s.VerifyPassword(userInfo.HashedPassword, dto.Password))
            .Throws(new Exception("Invalid password"));

        // Act
        Func<Task> act = async () => await _sut.Handle(dto, ip);

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("Invalid password");
    }
}
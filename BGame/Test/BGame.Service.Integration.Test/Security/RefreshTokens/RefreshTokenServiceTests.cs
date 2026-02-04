using BGame.Entities.Security.RefreshTokens;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Common.Interfaces.identity;
using BGame.Services.Security.RefreshTokens.Contracts;
using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;
using BGame.Services.Security.RefreshTokens.Exceptions;
using BGame.Services.Security.UserDevices.Exceptions;
using BGame.Services.Security.UserSessions.Exceptions;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Security.RefreshTokens;
using BGame.TestTools.Security.RefreshTokens.DTOs;
using BGame.TestTools.Security.UserDevices;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BGame.Service.Integration.Test.Security.RefreshTokens;

public class RefreshTokenServiceTests : BusinessIntegrationTest
{
    private readonly RefreshTokenService _sut;
    private readonly Mock<IIdentityService> _identityServiceMock;
    private readonly DateTime _dateTimeNow =DateTime.UtcNow;
    private readonly string _tokenHashed =
        "HashedToken_like_this_bu434liu32g4liu23";

    public RefreshTokenServiceTests()
    {
        var dateTimeServiceMock = new Mock<DateTimeService>();
        _identityServiceMock = new Mock<IIdentityService>();

        _sut = RefreshTokenServiceFactory.Generate(
            SetupContext,
            dateTimeServiceMock.Object,
            _identityServiceMock.Object);

        dateTimeServiceMock.Setup(_ => _.Now()).Returns(_dateTimeNow);
        _identityServiceMock.Setup(_ => _.HashString(It.IsAny<string>()))
            .Returns(_tokenHashed);
    }

    [Fact]
    public async Task Add_create_and_add_new_refresh_token_properly()
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var dto = new AddRefreshTokenDtoBuilder().Build();

        await _sut.Add(userDevice.Id, dto);

        var expected = await ReadContext.Set<RefreshToken>().SingleAsync();
        expected.DeviceId.Should().Be(userDevice.Id);
        expected.TokenHashed.Should().Be(_tokenHashed);
        expected.ExpiresAt.Should().Be(dto.ExpiresAt);
        expected.CreatedAt.Should().Be(_dateTimeNow);
        expected.CreatedByIp.Should().Be(dto.CreatedByIp);
        expected.RevokedAt.Should().BeNull();
        expected.RevokedByIp.Should().BeNull();
        expected.RevokedReason.Should().BeNull();
    }

    [Theory]
    [InlineData(-1)]
    public async Task
        Add_throw_UserDeviceNotFoundException_when_user_device_not_found(
            long userDeviceId)
    {
        var dto = new AddRefreshTokenDtoBuilder().Build();

        var expected = async () => await _sut.Add(userDeviceId, dto);

        await expected.Should()
            .ThrowExactlyAsync<ActiveUserDeviceNotFoundException>();
    }

    [Fact]
    public async Task Validate_validate_and_returns_refreshToken_id_properly()
    {
        var user  = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";
        
        var result=await _sut.Validate(plainToken,userDevice.DeviceId);

        var expected = await ReadContext.Set<RefreshToken>()
            .SingleAsync();
        expected.Should().BeEquivalentTo(refreshToken,_=>_.Excluding(_=>_.Device));
        expected.Id.Should().Be(result.RefreshTokenId);
    }

    [Fact]
    public async Task Validate_throw_RefreshTokenNotFoundException_when_refresh_token_not_found()
    {
        _identityServiceMock.Setup(_ => _.HashString(It.IsAny<string>()))
            .Returns("something-fake-that-not-exists");
        var deviceId = "2";
        var plainToken = "plain-token";

        var expected = async () => await _sut.Validate(plainToken, deviceId);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenNotFoundException>();
    }

    [Fact]
    public async Task
        Validate_throw_RefreshTokenExpiredException_when_refresh_token_expired()
    {
        var user  = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .WithExpiresAt(_dateTimeNow.AddMinutes(-1))
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";

        var expected = async () =>  await _sut.Validate(plainToken, userDevice.DeviceId);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenExpiredException>();
    }

    [Fact]
    public async Task
        Validate_throw_RefreshTokenRevokedException_when_refresh_token_revoked()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .WithRevokedAt(_dateTimeNow.AddMinutes(-1))
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";

        var expected = async () => await _sut.Validate(plainToken, userDevice.DeviceId);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenRevokedException>();
    }

    [Fact]
    public async Task
        Validate_throw_RefreshTokenInvalidDeviceException_when_input_userDevice_id_is_not_match_wit_refreshToken_deviceId()
    {
         var user  = new UserBuilder().Build();
         Save(user);
        var anotherUser  = new UserBuilder().Build();
        Save(anotherUser);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .WithDeviceId("1")
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed) 
            .Build();
        Save(refreshToken);
        var anotherUserDevice = new UserDeviceBuilder()
            .WithUserId(anotherUser.Id)
            .WithDeviceId("2")
            .Build();
        Save(anotherUserDevice);
        var plainToken = "plain-token";

        var expected = async () =>
            await _sut.Validate(plainToken, anotherUserDevice.DeviceId);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenInvalidDeviceException>();
    }

    [Fact]
    public async Task
        Validate_throw_UserBlockedException_when_user_is_blocked()
    {
        var user = new UserBuilder()
            .WithIsBlocked(true)
            .Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";

        var expected = async () =>
            await _sut.Validate(plainToken, userDevice.DeviceId);

       await expected.Should()
          .ThrowExactlyAsync<UserBlockedException>();
    }
    [Fact]
    public async Task
        Validate_throw_UserDeviceBlockedException_when_device_is_blocked()
    {
        var user  = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .WithIsBlocked(true)
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";

        var expected = async () =>
            await _sut.Validate(plainToken, userDevice.DeviceId);

        await expected.Should()
            .ThrowExactlyAsync<UserDeviceBlockedException>();
    }

    [Fact]
    public async Task
        Validate_throw_DeviceNotFoundException_when_device_does_not_exist()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .WithDeviceId("real-deviceId")
            .Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed(_tokenHashed)
            .Build();
        Save(refreshToken);
        var plainToken = "plain-token";
        var fakeDeviceId = "fake-deviceId";
        
        var expected = async () =>
            await _sut.Validate(plainToken, fakeDeviceId);

        await expected.Should()
            .ThrowExactlyAsync<DeviceNotFoundException>();
        
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("notNull", "192.168.1.1")]
    public async Task Revoke_revoke_refreshToken_properly(string? reason,
        string? revokedByIp)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id).Build();
        Save(refreshToken);
        var dto = new RevokeRefreshTokenDto()
        {
            RevokedByIp = revokedByIp,
            Reason = reason
        };

        await _sut.Revoke(refreshToken.Id, dto);

        var expected = await ReadContext.Set<RefreshToken>().SingleAsync();
        expected.Should().BeEquivalentTo(refreshToken, _ => _
            .Excluding(_ => _.Device)
            .Excluding(_ => _.RevokedAt)
            .Excluding(_ => _.RevokedReason)
            .Excluding(_ => _.RevokedByIp));
        expected.RevokedByIp.Should().Be(dto.RevokedByIp);
        expected.RevokedReason.Should().Be(dto.Reason);
        expected.RevokedAt.Should().Be(_dateTimeNow);
    }

    [Theory]
    [InlineData(-1)]
    public async Task Revoke_throw_RefreshTokenNotFoundException_when_refreshToken_not_found(long refreshTokenId)
    {
        var dto = new RevokeRefreshTokenDto()
        {
            RevokedByIp = "192.168.1.1",
            Reason = "reason"
        };

        var expected = async () => await _sut.Revoke(refreshTokenId, dto);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenNotFoundException>();
    }

    [Fact]
    public async Task
        Revoke_throw_RefreshTokenRevokedException_when_refreshToken_already_revoked()
    {
        var device = new UserDeviceBuilder().Build();
        Save(device);
        var refreshToken = new RefreshTokenBuilder(device.Id)
            .WithRevokedAt(_dateTimeNow.AddMinutes(-1))
            .Build();
        Save(refreshToken);
        var dto = new RevokeRefreshTokenDto()
        {
            RevokedByIp = "192.168.1.1",
            Reason = "reason"
        };

        var expected = async () => await _sut.Revoke(refreshToken.Id, dto);

        await expected.Should()
            .ThrowExactlyAsync<RefreshTokenRevokedException>();
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("notNull", "192.168.1.1")]
    public async Task
        RevokeAllForDevice_revoke_all_refreshTokens_by_userDevice_id_properly(
            string? reason,
            string? revokedByIp)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var firstRefreshToken = new RefreshTokenBuilder(userDevice.Id).Build();
        Save(firstRefreshToken);
        var secondRefreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithTokenHashed("secondHashed")
            .Build();
        Save(secondRefreshToken);
        var dto = new RevokeAllForDeviceDto()
        {
            RevokedByIp = revokedByIp,
            Reason = reason
        };

        await _sut.RevokeAllForDevice(userDevice.Id, dto);

        var expected = await ReadContext.Set<RefreshToken>().ToListAsync();
        expected.Should().HaveCount(2);
        expected.All(_ => _.RevokedAt == _dateTimeNow).Should().BeTrue();
        expected.All(_ => _.RevokedByIp == dto.RevokedByIp).Should().BeTrue();
        expected.All(_ => _.RevokedReason == dto.Reason).Should().BeTrue();
        expected.First(_ => _.Id == firstRefreshToken.Id).Should()
            .BeEquivalentTo(firstRefreshToken, _ => _
                .Excluding(_ => _.Device)
                .Excluding(_ => _.RevokedAt)
                .Excluding(_ => _.RevokedReason)
                .Excluding(_ => _.RevokedByIp));
        expected.First(_ => _.Id == secondRefreshToken.Id).Should()
            .BeEquivalentTo(secondRefreshToken, _ => _
                .Excluding(_ => _.Device)
                .Excluding(_ => _.RevokedAt)
                .Excluding(_ => _.RevokedReason)
                .Excluding(_ => _.RevokedByIp));
    }

    [Theory]
    [InlineData(-1)]
    public async Task
        RevokeAllForDevice_throw_UserDeviceNotFoundException_when_userDevice_not_found(
            long userDeviceId)
    {
        var dto = new RevokeAllForDeviceDto();

        var expected = async () =>
            await _sut.RevokeAllForDevice(userDeviceId, dto);

        await expected.Should()
            .ThrowExactlyAsync<ActiveUserDeviceNotFoundException>();
    }

    [Fact]
    public async Task
        RevokeAllForDevice_throw_AllRefreshTokensAlreadyRevokedException_when_all_refreshTokens_already_revoked()
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var refreshToken = new RefreshTokenBuilder(userDevice.Id)
            .WithRevokedAt(DateTime.UtcNow)
            .Build();
        Save(refreshToken);
        var dto = new RevokeAllForDeviceDto();
        
        var expected = async () =>
            await _sut.RevokeAllForDevice(userDevice.Id, dto);

        await expected.Should()
            .ThrowExactlyAsync<AllRefreshTokensAlreadyRevokedException>();
    }
}
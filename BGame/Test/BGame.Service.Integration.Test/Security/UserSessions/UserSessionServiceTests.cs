using BGame.Entities.Security.UserSessions;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.UserSessions.Contracts;
using BGame.Services.Security.UserSessions.Contracts.DTOs.Request;
using BGame.Services.Security.UserSessions.Exceptions;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Security.UserDevices;
using BGame.TestTools.Security.UserSessions;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BGame.Service.Integration.Test.Security.UserSessions;

public class UserSessionServiceTests : BusinessIntegrationTest
{
    private readonly UserSessionService _sut;
    private readonly DateTime _dateTimeNow;

    public UserSessionServiceTests()
    {
        _dateTimeNow = new DateTime(2020, 1, 1);
        var datTimeService = new Mock<DateTimeService>();

        _sut = UserSessionServiceFactory.Generate(
            SetupContext,
            datTimeService.Object);

        datTimeService.Setup(_ => _.Now()).Returns(_dateTimeNow);
    }

    [Fact]
    public async Task Create_create_and_add_new_userSession_properly()
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var dto = new AddUserSessionDto()
        {
            Jit = Guid.NewGuid().ToString(),
            ExpiresAt = _dateTimeNow.AddMinutes(15),
        };

        await _sut.Add(userDevice.Id, dto);

        var expected = await ReadContext.Set<UserSession>().SingleAsync();
        expected.AccessTokenJti.Should().Be(dto.Jit);
        expected.ExpiresAt.Should().Be(dto.ExpiresAt);
        expected.DeviceId.Should().Be(userDevice.Id);
        expected.CreatedAt.Should().Be(_dateTimeNow);
        expected.IsRevoked.Should().BeFalse();
        expected.RevokedAt.Should().BeNull();
        expected.RevokedReason.Should().BeNull();
    }

    [Fact]
    public async Task
        Create_throw_ActiveUserDeviceNotFoundException_when_user_device_is_blocked()
    {
        var userDevice = new UserDeviceBuilder()
            .WithIsBlocked(true)
            .Build();
        Save(userDevice);
        var dto = new AddUserSessionDto()
        {
            Jit = Guid.NewGuid().ToString(),
            ExpiresAt = _dateTimeNow.AddMinutes(15),
        };

        var expected = async () => await _sut.Add(userDevice.Id, dto);

        await expected.Should()
            .ThrowExactlyAsync<ActiveUserDeviceNotFoundException>();
    }

    [Fact]
    public async Task
        Create_throw_ActiveUserDeviceNotFoundException_when_user_device_not_found()
    {
        var fakeUserDeviceId = -1;
        var dto = new AddUserSessionDto()
        {
            Jit = Guid.NewGuid().ToString(),
            ExpiresAt = _dateTimeNow.AddMinutes(15),
        };

        var expected = async () => await _sut.Add(fakeUserDeviceId, dto);

        await expected.Should()
            .ThrowExactlyAsync<ActiveUserDeviceNotFoundException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        Revoke_revoke_userSession_with_or_without_reason_properly(
            string? reason)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var userSession = new UserSessionBuilder(userDevice.Id).Build();
        Save(userSession);

        await _sut.Revoke(userSession.Id, reason);
        
        var expected = await ReadContext.Set<UserSession>().SingleAsync();
        expected.RevokedAt.Should().Be(_dateTimeNow);
        expected.RevokedReason.Should().Be(reason);
        expected.IsRevoked.Should().BeTrue();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        Revoke_throw_UserSessionNotFoundException_when_user_session_not_found(
            string? reason)
    {
        var fakeUserSessionId = -1;

        var expected = async () =>
            await _sut.Revoke(fakeUserSessionId, reason);

        await expected.Should()
            .ThrowExactlyAsync<UserSessionNotFoundException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        Revoke_throw_UserSessionAlreadyRevokedException_when_user_session_is_already_revoked(
            string? reason)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var userSession = new UserSessionBuilder(userDevice.Id)
            .WithIsRevoked(true)
            .Build();
        Save(userSession);

        var expected = async () =>
            await _sut.Revoke(userSession.Id, reason);

        await expected.Should()
            .ThrowExactlyAsync<UserSessionAlreadyRevokedException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        RevokeAllWithDeviceId_revoke_all_userSessions_for_device_with_or_without_reason_properly(
            string? reason)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var firstUserSession = new UserSessionBuilder(userDevice.Id).Build();
        Save(firstUserSession);
        var secondUserSession = new UserSessionBuilder(userDevice.Id).Build();
        Save(secondUserSession);

        await _sut.RevokeAllWithDeviceId(userDevice.Id, reason);

        var expected = await ReadContext.Set<UserSession>().ToListAsync();
        expected.Should().ContainSingle(_ =>
                _.Id == firstUserSession.Id &&
                _.IsRevoked &&
                _.RevokedAt == _dateTimeNow &&
                _.RevokedReason == reason)
            .And.ContainSingle(_ =>
                _.Id == secondUserSession.Id &&
                _.IsRevoked &&
                _.RevokedAt == _dateTimeNow &&
                _.RevokedReason == reason);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        RevokeAllWithDeviceId_throw_ActiveUserDeviceNotFoundException_when_userDevice_not_found(
            string? reason)
    {
        var fakeUserDeviceId = -1;

        var expected = async () =>
            await _sut.RevokeAllWithDeviceId(fakeUserDeviceId, reason);

        await expected.Should()
            .ThrowExactlyAsync<ActiveUserDeviceNotFoundException>();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("notNull")]
    public async Task
        RevokeAllWithDeviceId_throw_AllUserSessionsAlreadyRevokedException_when_all_device_sessions_are_already_revoked(
            string? reason)
    {
        var userDevice = new UserDeviceBuilder().Build();
        Save(userDevice);
        var userSession = new UserSessionBuilder(userDevice.Id)
            .WithIsRevoked(true)
            .Build();
        Save(userSession);

        var expected = async () =>
            await _sut.RevokeAllWithDeviceId(userDevice.Id, reason);

        await expected.Should()
            .ThrowExactlyAsync<AllUserSessionsAlreadyRevokedException>();
    }
    
    
}
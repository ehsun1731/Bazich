using BGame.Entities.Security.UserDevices;
using BGame.Infrastructure.DateTimes.Services;
using BGame.Services.Common.Interfaces.DateTimes;
using BGame.Services.Security.UserDevices.Contracts;
using BGame.Services.Security.UserDevices.Exceptions;
using BGame.Services.Users.Exceptions;
using BGame.TestTools.Infrastructure.DataBaseConfig.Integration;
using BGame.TestTools.Security.UserDevices;
using BGame.TestTools.Security.UserDevices.DTOs;
using BGame.TestTools.Users;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace BGame.Service.Integration.Test.Security.UserDevices;

public class UserDeviceServiceTests : BusinessIntegrationTest
{
    private readonly UserDeviceService _sut;
    private readonly DateTime _dateTimeNow;

    public UserDeviceServiceTests()
    {
        var datTimeService = new Mock<DateTimeService>();
        
        _sut = UserDeviceServiceFactory.Generate(
            SetupContext,
            datTimeService.Object);

        datTimeService.Setup(_ => _.Now()).Returns(_dateTimeNow);
    }

    [Fact]
    public async Task RegisterOrUpdate_create_and_add_new_userDevice_and_return_id_properly()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var dto = new RegisterUserDeviceDtoBuilder().Build();

        var result = await _sut.RegisterOrUpdate(user.Id, dto);

        var expected = await ReadContext.Set<UserDevice>().SingleAsync();
        expected.Id.Should().Be(result);
        expected.UserId.Should().Be(user.Id);
        expected.DeviceId.Should().Be(dto.DeviceId);
        expected.DeviceName.Should().Be(dto.DeviceName);
        expected.OsVersion.Should().Be(dto.OsVersion);
        expected.AppVersion.Should().Be(dto.AppVersion);
        expected.FirstLoginAt.Should().Be(_dateTimeNow);
        expected.LastLoginAt.Should().Be(_dateTimeNow);
        expected.IsBlocked.Should().BeFalse();
        expected.RefreshTokens.Should().BeEmpty();
        expected.Sessions.Should().BeEmpty();
    }

    [Fact]
    public async Task RegisterOrUpdate_update_userDevice_and_return_id_properly()
    {
        var firstLoginAt = new DateTime(2020, 02, 01, 00, 00, 00);
        var user = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .WithFirstLoginAt(firstLoginAt)
            .Build();
        Save(userDevice);
        var dto = new RegisterUserDeviceDtoBuilder()
            .WithDeviceId(userDevice.DeviceId)
            .Build();

        var result = await _sut.RegisterOrUpdate(user.Id, dto);

        var expected = await ReadContext.Set<UserDevice>().SingleAsync();
        expected.Id.Should().Be(result);
        expected.UserId.Should().Be(userDevice.UserId);
        expected.DeviceId.Should().Be(userDevice.DeviceId);
        expected.FirstLoginAt.Should().Be(userDevice.FirstLoginAt);
        expected.DeviceName.Should().Be(dto.DeviceName);
        expected.OsVersion.Should().Be(dto.OsVersion);
        expected.AppVersion.Should().Be(dto.AppVersion);
        expected.LastLoginAt.Should().Be(_dateTimeNow);
        expected.IsBlocked.Should().BeFalse();
        expected.RefreshTokens.Should().BeEmpty();
        expected.Sessions.Should().BeEmpty();
    }

    [Fact]
    public async Task RegisterOrUpdate_throw_UserNotFoundException_when_user_not_found()
    {
        var userId = Guid.NewGuid().ToString();
        var dto = new RegisterUserDeviceDtoBuilder().Build();

        var expected = async () => await _sut.RegisterOrUpdate(userId, dto);

        await expected.Should().ThrowExactlyAsync<UserNotFoundException>();
    }

    [Fact]
    public async Task
        RegisterOrUpdate_throw_UserBlockedException_when_user_is_blocked()
    {
        var user = new UserBuilder()
            .WithIsBlocked(true)
            .Build();
        Save(user);
        var dto = new RegisterUserDeviceDtoBuilder().Build();

        var expected = async () => await _sut.RegisterOrUpdate(user.Id, dto);

        await expected.Should().ThrowExactlyAsync<UserBlockedException>();
    }

    [Fact]
    public async Task
        RegisterOrUpdate_throw_DeviceIdBlockedException_when_user_is_blocked()
    {
        var user = new UserBuilder().Build();
        Save(user);
        var userDevice = new UserDeviceBuilder()
            .WithUserId(user.Id)
            .WithIsBlocked(true)
            .Build();
        Save(userDevice);
        var dto = new RegisterUserDeviceDtoBuilder()
            .WithDeviceId(userDevice.DeviceId)
            .Build();

        var expected = async () => await _sut.RegisterOrUpdate(user.Id, dto);

        await expected.Should().ThrowExactlyAsync<DeviceIdBlockedException>();
    }
}
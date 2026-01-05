using BGame.Entities.Security.UserDevices;

namespace BGame.TestTools.Security.UserDevices;

public class UserDeviceBuilder
{
    private readonly UserDevice _userDevice;

    public UserDeviceBuilder()
    {
        _userDevice = new UserDevice()
        {
            UserId = "userId",
            DeviceId = "deviceId",
            DeviceName = "deviceName",
            OsVersion = "osVersion",
            AppVersion = "appVersion",
            FirstLoginAt = DateTime.UtcNow,
            LastLoginAt = DateTime.UtcNow,
            IsBlocked = false
        };
    }

    public UserDeviceBuilder WithUserId(string userId)
    {
        _userDevice.UserId = userId;
        return this;
    }

    public UserDeviceBuilder WithDeviceId(string deviceId)
    {
        _userDevice.DeviceId = deviceId;
        return this;
    }

    public UserDeviceBuilder WithDeviceName(string deviceName)
    {
        _userDevice.DeviceName = deviceName;
        return this;
    }

    public UserDeviceBuilder WithOsVersion(string osVersion)
    {
        _userDevice.OsVersion = osVersion;
        return this;
    }

    public UserDeviceBuilder WithAppVersion(string appVersion)
    {
        _userDevice.AppVersion = appVersion;
        return this;
    }

    public UserDeviceBuilder WithFirstLoginAt(DateTime firstLoginAt)
    {
        _userDevice.FirstLoginAt = firstLoginAt;
        return this;
    }

    public UserDeviceBuilder WithLastLoginAt(DateTime lastLoginAt)
    {
        _userDevice.LastLoginAt = lastLoginAt;
        return this;
    }

    public UserDeviceBuilder WithIsBlocked(bool isBlocked)
    {
        _userDevice.IsBlocked = isBlocked;
        return this;
    }

    public UserDevice Build()
    {
        return _userDevice;
    }
}
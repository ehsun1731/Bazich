using BGame.Services.Security.UserDevices.Contracts.DTOs.Request;

namespace BGame.TestTools.Security.UserDevices.DTOs;

public class RegisterUserDeviceDtoBuilder
{
    private readonly RegisterUserDeviceDto _dto;

    public RegisterUserDeviceDtoBuilder()
    {
        _dto = new RegisterUserDeviceDto()
        {
            DeviceId = "TestDevice",
            DeviceName = "TestDevice",
            AppVersion = "1.0",
            OsVersion = "1.1",
        };
    }

    public RegisterUserDeviceDtoBuilder WithDeviceId(string deviceId)
    {
        _dto.DeviceId = deviceId;
        return this;
    }

    public RegisterUserDeviceDtoBuilder WithDeviceName(string deviceName)
    {
        _dto.DeviceName = deviceName;
        return this;
    }

    public RegisterUserDeviceDtoBuilder WithAppVersion(string appVersion)
    {
        _dto.AppVersion = appVersion;
        return this;
    }

    public RegisterUserDeviceDtoBuilder WithOsVersion(string osVersion)
    {
        _dto.OsVersion = osVersion;
        return this;
    }

    public RegisterUserDeviceDto Build()
    {
        return _dto;
    }
}
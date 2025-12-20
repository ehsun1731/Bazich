using BGame.Contracts;

namespace BGame.Services.Common.Interfaces.ClientIps;

public interface ClientIpService : IService
{
    string GetClientIp();
}
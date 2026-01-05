using BGame.Entities.Security.RefreshTokens;

namespace BGame.TestTools.Security.RefreshTokens;

public class RefreshTokenBuilder
{
    private readonly RefreshToken _refreshToken;

    public RefreshTokenBuilder(long userDeviceId)
    {
        _refreshToken = new RefreshToken()
        {
            DeviceId = userDeviceId,
            TokenHashed = "hashed-by-batman:2412st",
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(4),
            CreatedByIp = "192.168.1.1",
        };
    }

    public RefreshTokenBuilder WithTokenHashed(string tokenHashed)
    {
        _refreshToken.TokenHashed = tokenHashed;
        return this;
    }

    public RefreshTokenBuilder WithCreatedAt(DateTime createdAt)
    {
        _refreshToken.CreatedAt = createdAt;
        return this;
    }

    public RefreshTokenBuilder WithExpiresAt(DateTime expiresAt)
    {
        _refreshToken.ExpiresAt = expiresAt;
        return this;
    }

    public RefreshTokenBuilder WithCreatedByIp(string createdByIp)
    {
        _refreshToken.CreatedByIp = createdByIp;
        return this;
    }

    public RefreshTokenBuilder WithRevokedAt(DateTime? dateTime = null)
    {
        _refreshToken.RevokedAt = dateTime ?? DateTime.UtcNow;
        return this;
    }

    public RefreshTokenBuilder WithRevokedByIp(string? revokedByIp = null)
    {
        _refreshToken.RevokedByIp = revokedByIp ?? "192.168.1.1";
        return this;
    }

    public RefreshTokenBuilder WithRevokedReason(string? revokedReason = null)
    {
        _refreshToken.RevokedReason = revokedReason ?? "reason";
        return this;
    }

    public RefreshToken Build()
    {
        return _refreshToken;
    }
}
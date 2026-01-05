using BGame.Services.Security.RefreshTokens.Contracts.DTOs.Request;

namespace BGame.TestTools.Security.RefreshTokens.DTOs;

public class AddRefreshTokenDtoBuilder
{
    private readonly AddRefreshTokenDto _dto;

    public AddRefreshTokenDtoBuilder()
    {
        _dto = new AddRefreshTokenDto()
        {
            ExpiresAt = DateTime.Now.AddMinutes(10),
            CreatedByIp = "127.0.0.1",
            Token = "Token"
        };
    }

    public AddRefreshTokenDtoBuilder WithExpiresAt(DateTime expiresAt)
    {
        _dto.ExpiresAt = expiresAt;
        return this;
    }

    public AddRefreshTokenDtoBuilder WithCreatedByIp(string createdByIp)
    {
        _dto.CreatedByIp = createdByIp;
        return this;
    }

    public AddRefreshTokenDtoBuilder WithTokenHashed(string tokenHashed)
    {
        _dto.Token = tokenHashed;
        return this;
    }

    public AddRefreshTokenDto Build()
    {
        return _dto;
    }
}
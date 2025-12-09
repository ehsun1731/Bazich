using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Users.Contracts.DTOs.Response;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BGame.Infrastructure.Security;

public class TokenService(
    IConfiguration config)
    :ITokenService
{
    
    private readonly TimeSpan _accessTokenLifetime = TimeSpan.FromHours(8);
    
    public string OldGenerateToken(BaseUserInformationDto user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(s: config["Jwt:Secret"]);
        
        var claims = new List<Claim>
        {
            new("userid", user.Id),
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Name, $"{user.FirstName} {user.LastName}"),
            new(JwtRegisteredClaimNames.PhoneNumber, user.PhoneNumber),
            new(JwtRegisteredClaimNames.Email, user.Email!),
        };

        claims.AddRange(user.Roles.Select(role =>
            new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims: claims),
            Expires = DateTime.UtcNow.Add(value: _accessTokenLifetime),
            Issuer = config[key: "Jwt:Issuer"],
            Audience = config[key: "Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                key: new SymmetricSecurityKey(key: key), algorithm: SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor: tokenDescriptor);
        return tokenHandler.WriteToken(token: token);
    }

    public CreateAccessTokenResultDto CreateAccessToken(BaseUserInformationDto user, long deviceId)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(config["Jwt:Secret"]);

        var jti = Guid.NewGuid().ToString("N");

        var claims = new List<Claim>
        {
            new("userid", user.Id),
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Jti, jti),
            new("device_id", deviceId.ToString()),
            new(JwtRegisteredClaimNames.Name, $"{user.FirstName} {user.LastName}")
        };

        if (!string.IsNullOrWhiteSpace(user.PhoneNumber))
            claims.Add(new Claim(JwtRegisteredClaimNames.PhoneNumber, user.PhoneNumber));

        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));

        claims.AddRange(user.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(_accessTokenLifetime),
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(descriptor);
        return new CreateAccessTokenResultDto()
        {
            AccessToken = tokenHandler.WriteToken(token),
            Jit = jti
        };
    }

    public string CreateRefreshToken()
    {

        var token =
            Convert.ToBase64String(RandomNumberGenerator.GetBytes(64))
            + Guid.NewGuid();
        return token;
    }

    
    public string HashRefreshToken(string refreshToken)
    {
        return BCrypt.Net.BCrypt.HashPassword(refreshToken);
    }
}
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Users.Contracts.DTOs.Response;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BGame.Infrastructure.Security;

public class TokenService(IConfiguration config):ITokenService
{
    
    private readonly TimeSpan _tokenLifetime = TimeSpan.FromHours(8);
    
    public string GenerateToken(BaseUserInformationDto user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(s: config["Jwt:Secret"]);
        
        var claims = new List<Claim>
        {
            new("userid", user.Id),
            new("gamenetid", user.GamenetId),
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
            Expires = DateTime.UtcNow.Add(value: _tokenLifetime),
            Issuer = config[key: "Jwt:Issuer"],
            Audience = config[key: "Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                key: new SymmetricSecurityKey(key: key), algorithm: SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor: tokenDescriptor);
        return tokenHandler.WriteToken(token: token);
    }
}
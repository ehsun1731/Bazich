using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BGame.Services.Common.Interfaces.Security;
using BGame.Services.Users.Contracts.DTOs.Response;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BGame.Infrastructure.Security;

public class TokenService(IConfiguration config):Services.Common.Interfaces.Security.TokenService
{
    
    private readonly TimeSpan _tokenLifetime = TimeSpan.FromHours(8);
    
    public string GenerateToken(BaseUserInformationDto user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(config["Jwt:Secret"]);
        
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Name, $"{user.FirstName} {user.LastName}"),
            new(JwtRegisteredClaimNames.PhoneNumber, user.PhoneNumber),
            new("userid", user.Id)
        };
        
        claims.AddRange(user.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(_tokenLifetime),
            Issuer = config["Jwt:Issuer"],
            Audience = config["Jwt:Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
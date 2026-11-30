using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

using OnlineShop.Models;

namespace OnlineShop.Infrastructure.Auth;

// СОЗДАНИЕ ТОКЕНА

public class JwtTokenGenerator(IOptions<JwtOptions> options)
{
    private JwtOptions _jwt_opt = options.Value;
    public (string Token, DateTime expiresAt) Generate(User user)
    {
        var expiresAt = DateTime.UtcNow.AddMinutes(_jwt_opt.ExpiresMinutes);

        var claims = new List<Claim> // ИНФОРМАЦИЯ О ПОЛЬЗОВАТЕЛЕ
        {
          new (JwtRegisteredClaimNames.Sub, user.Id.ToString()),
          new (JwtRegisteredClaimNames.Email, user.Email),
          new (JwtRegisteredClaimNames.UniqueName, user.UserName),
          new (ClaimTypes.Role, user.Role),
          new (JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // УНИКАЛЬНЫЙ ID ТОКЕНА 
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt_opt.Secret)); // КЛЮЧ ДЛЯ ПОДПИСИ
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt_opt.Issuer,
            audience: _jwt_opt.Audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
    } 
}

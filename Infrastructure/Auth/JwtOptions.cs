using System.ComponentModel.DataAnnotations;
namespace OnlineShop.Infrastructure.Auth;

// НАСТРОЙКИ ТОКЕНА
public class JwtOptions
{
    public string SectionName = "Jwt";
    
    [Required, MinLength(32)]
    public string Secret {get; set;} = string.Empty;

    [Required]
    public string Issuer {get; set;} = string.Empty;

    [Required]
    public string Audience {get; set;} = string.Empty;

    [Range(1, 1440)]
    public int ExpiresMinutes {get; set;}

    [Range(1, 90)]
    public int RefreshTokenExpiresDays {get; set;} = 7;
}
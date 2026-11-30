namespace OnlineShop.Models.Dtos.Auth;
using OnlineShop.Models.Dtos.User;

public class AuthResponse
{
    public string AccessToken {get; set;} = string.Empty;
    public string RefreshToken {get; set;} = string.Empty;
    public DateTime AccessTokenExpiresAt {get; set;}
    public UserDto User {get; set;} = new();
}
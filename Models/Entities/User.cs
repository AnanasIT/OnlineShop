using OnlineShop.Models.Entities;
namespace OnlineShop.Models;

public class User : BaseEntity
{
    public string UserName {get; set;} = string.Empty;
    public string HashPassword {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string Role {get; set;} = Roles.User;

    public string FirstName {get; set;} = string.Empty;
    public string SurName {get; set;} = string.Empty;
    public string? MiddleName {get; set;}

    public List<Order> Orders {get; set;} = new();
    public List<RefreshToken> RefreshTokens {get; set;} = new();

}


public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}
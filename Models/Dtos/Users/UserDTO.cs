namespace OnlineShop.Models.Dtos.User;

public class UserDto
{
    public int Id {get; set;}
    public string Email {get; set;} = string.Empty;
    public string UserName {get; set;} = string.Empty;
    public string FirstName {get; set;} = string.Empty;
    public string SurName {get; set;} = string.Empty;
    public string? MiddleName {get; set;}
    public string Role {get; set;} = string.Empty;
    public DateTime CreatedAt {get; set;}
}
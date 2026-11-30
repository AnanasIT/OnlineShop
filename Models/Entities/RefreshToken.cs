using OnlineShop.Models.Entities;
namespace OnlineShop.Models;

public class RefreshToken : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = default!;
    public string Token { get; set; } = default!;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; } // null - токен активен, not null - токен отозван
    public string? ReplacedByToken { get; set;} 
}
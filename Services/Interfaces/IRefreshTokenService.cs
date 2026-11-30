using OnlineShop.Models;
namespace OnlineShop.Implementations.IRefreshService;

public interface IRefreshTokenService
{
    Task<RefreshToken> GenerateTokenAsync(int userId, CancellationToken ct = default); // генерация нового токена
    Task<RefreshToken> ValidateAsync(string token, CancellationToken ct = default); // проверка токена
    Task<(RefreshToken old, RefreshToken New)> RotateAsync(string oldToken, CancellationToken ct = default); // выдача новго токена
    Task RevokeAllAsync(int userId, CancellationToken ct = default); // отозвать все токены
    Task RevokeAsync(string token, CancellationToken ct = default); // отозвать конкретный токен
}
using OnlineShop.Models;
using OnlineShop.Models.Dtos.Auth;
namespace OnlineShop.Implementations.IAuth;

public interface IAuthService
{
    public Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    public Task<AuthResponse> LoginAsync (LoginRequest request, CancellationToken ct = default);
    public Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct = default);
    public Task LogoutAsync(string refreshToken, CancellationToken ct = default);
}
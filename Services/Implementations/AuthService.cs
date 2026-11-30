using Microsoft.EntityFrameworkCore;

using OnlineShop.Infrastructure.Auth;
using OnlineShop.Implementations.IAuth;
using OnlineShop.Models.Dtos;
using OnlineShop.Data;
using OnlineShop.Models.Dtos.Auth;
using OnlineShop.Implementations.HashPasswordService;
using OnlineShop.Models;
using OnlineShop.Models.Dtos.User;
using OnlineShop.Implementations.IRefreshService;

namespace OnlineShop.Implementations;

public class AuthService : IAuthService
{
    private AppDbContext _db;
    private JwtTokenGenerator _jwt;
    private ILogger<AuthService> _logger;
    private IRefreshTokenService _refreshTokenService;

    public AuthService(AppDbContext db, JwtTokenGenerator jwt, 
                            ILogger<AuthService> logger, IRefreshTokenService refreshservice)
    {
        _db = db;
        _jwt = jwt;
        _logger = logger;
        _refreshTokenService = refreshservice;
    }



    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var findUser = await _db.Users.FirstOrDefaultAsync(t => t.UserName == request.UserName, ct);
        if (findUser is not null) {
            throw new InvalidOperationException("Пользователь с таким username уже существует");
        }

        var findEmail = await _db.Users.FirstOrDefaultAsync(t => t.Email == request.Email);
        if (findEmail is not null) {
            throw new InvalidOperationException("Пользователь с таким Email уже существует");
        }

        User newUser = new User
        {
            UserName = request.UserName,
            FirstName = request.FirstName,
            SurName = request.SurName,
            MiddleName = request.MiddleName,
            Role = Roles.User,
            Email = request.Email,
            HashPassword = await HashPasswordServ.PasswordHashAsync(request.Password)
        };

        await _db.Users.AddAsync(newUser);
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation($"Пользователь {request.UserName} зарегистрирован!");

        var (token, expiresAt) = _jwt.Generate(newUser);
        var refresh = await _refreshTokenService.GenerateTokenAsync(newUser.Id, ct);
        
        return new AuthResponse
        {
            AccessToken = token,
            RefreshToken = refresh.Token,
            AccessTokenExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = newUser.Id,
                UserName = newUser.UserName,
                Email = newUser.Email,
                FirstName = newUser.FirstName,
                SurName = newUser.SurName,
                MiddleName = newUser.MiddleName,
                Role = newUser.Role,
                CreatedAt = newUser.CreatedAt
            }
        };
    }



    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct= default)
    {
        var findUser = await _db.Users.FirstOrDefaultAsync(t => t.UserName == request.UserName, ct);
        if (findUser is null) {
            _logger.LogWarning($"Неудачный логин {request.UserName}");
            throw new UnauthorizedAccessException("Неверный username или пароль");
        }

        else if (request.Password is null || 
            !await HashPasswordServ.VerifyPasswordAsync(request.Password, 
                await HashPasswordServ.PasswordHashAsync(request.Password)))
                    {
                        _logger.LogWarning($"Неудачный пароль {request.UserName}");
                        throw new UnauthorizedAccessException("Неверный username или пароль");
                    }
            

        var (token, expiresAt) = _jwt.Generate(findUser);
        var refresh = await _refreshTokenService.GenerateTokenAsync(findUser.Id, ct);
        
        return new AuthResponse
        {
            AccessToken = token,
            RefreshToken = refresh.Token,
            AccessTokenExpiresAt = expiresAt,
            User = new UserDto
            {
                Id = findUser.Id,
                UserName = findUser.UserName,
                Email = findUser.Email,
                FirstName = findUser.FirstName,
                SurName = findUser.SurName,
                MiddleName = findUser.MiddleName,
                Role = findUser.Role,
                CreatedAt = findUser.CreatedAt
            }
        };
    }


    public async Task<AuthResponse> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        var (_, newToken) = await _refreshTokenService.RotateAsync(refreshToken, ct);
        var user = await _db.Users.FirstOrDefaultAsync(t => t.Id == newToken.UserId, ct);
        var (token, expiresAt) = _jwt.Generate(user);

        return new AuthResponse
            {
                AccessToken = token,
                RefreshToken = newToken.Token,        // ← уже создан в RotateAsync, НЕ генерим новый
                AccessTokenExpiresAt = expiresAt,
                User = new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    FirstName = user.FirstName,
                    SurName = user.SurName,
                    MiddleName = user.MiddleName,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt
                }
            };
    }       

    public async Task LogoutAsync(string refreshToken, CancellationToken ct = default)
    {
        await _refreshTokenService.RevokeAsync(refreshToken, ct);
    }
}


using OnlineShop.Implementations.IRefreshService;
using OnlineShop.Data;
using OnlineShop.Infrastructure.Auth;


using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OnlineShop.Models;

namespace OnlineShop.Implementations;

public class RefresTokenService : IRefreshTokenService
{
    AppDbContext _db;
    IOptions<JwtOptions> _options;
    ILogger<RefresTokenService> _logger;
    JwtOptions _opt;


    public RefresTokenService(AppDbContext db, IOptions<JwtOptions> options, 
                                ILogger<RefresTokenService> logger)
    {
        _db = db;
        _options = options;
        _logger = logger;
        _opt = options.Value;
    }


    // Создает новый рефреш токен для пользователя
    public async Task<RefreshToken> GenerateTokenAsync(int userId, CancellationToken ct = default)
    {
        var token = new RefreshToken {
            UserId = userId,
            Token = GenerateTokenString(),
            ExpiresAt = DateTime.UtcNow.AddDays(_opt.RefreshTokenExpiresDays)
        };

        await _db.RefreshTokens.AddAsync(token, ct);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation($"Refresh-Token создан для пользователя {userId}");
        return token;
    }


    // Проверка валидный ли токен для использования
    public async Task<RefreshToken> ValidateAsync(string token, CancellationToken ct = default)
    {
        var findToken = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token)
        ?? throw new UnauthorizedAccessException("Refresh-Token не найден");

        if (findToken.RevokedAt is not null) { // не отозван
            _logger.LogWarning($"Reuse revoked token for user={findToken.UserId}, revoking all");
            await RevokeAllAsync(findToken.UserId, ct);
            throw new UnauthorizedAccessException("Токен отозван. Войдите заново.");
        }

        if (findToken.ExpiresAt < DateTime.UtcNow) // не истек
            throw new UnauthorizedAccessException("Refresh-токен истёк");
        
        return findToken;
    }


    // отзыв староко токена и выдача нового
    public async Task<(RefreshToken old, RefreshToken New)> RotateAsync(string OldToken, CancellationToken ct = default)
    {
        var old = await ValidateAsync(OldToken, ct);
        var newToken = new RefreshToken {
            UserId = old.UserId,
            Token = GenerateTokenString(),
            ExpiresAt = DateTime.UtcNow.AddDays(_opt.RefreshTokenExpiresDays)
        };

        old.RevokedAt = DateTime.UtcNow;
        old.ReplacedByToken = newToken.Token;

        _db.RefreshTokens.Add(newToken);
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation($"Refresh-токен ротирован для user={old.UserId}");
        return (old, newToken);
    }



    // отзывает все активные токены пользователя
    public async Task RevokeAllAsync(int userId, CancellationToken ct = default)
    {
        var active = await _db.RefreshTokens.Where(t => t.UserId == userId && t.RevokedAt == null)
                                      .ToListAsync(ct);
        foreach (var t in active)
            t.RevokedAt = DateTime.UtcNow;
        
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation($"Отозвано {active.Count} токенов");
    }

    // отзывает конкретный токен пользователя 
    public async Task RevokeAsync(string token, CancellationToken ct = default) {
        var findToken = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token, ct);
        
        switch (findToken is null || findToken.RevokedAt is not null)
        {
            case true:
                return;
        }

        findToken.RevokedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        _logger.LogInformation($"Refresh-Token отозван у {findToken.UserId}");
    }


    private static string GenerateTokenString()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }
}

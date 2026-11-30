using OnlineShop.Implementations.ICache;
using System.Text;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace OnlineShop.Implementations.Cache;

public class RedisCacheService(IDistributedCache cache, ILogger<RedisCacheService> logger) : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };


    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        try
        {
            var data = await cache.GetStringAsync(key, ct); // читаем строку из кэша
            if (data is null) {
                logger.LogDebug($"Cache miss: {key}");
                return default;
            }

            logger.LogDebug($"Cache hit: {key}");
            return JsonSerializer.Deserialize<T>(data, JsonOptions); // из JSON в объект
        }

        catch (Exception ex)
        {
            logger.LogWarning($"Cache read failed {ex.Message}", key);
            return default;
        }
    }


    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, JsonOptions); // из объкета в JSON
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl ?? TimeSpan.FromMinutes(5) // умрет через 5 минут
            };

            await cache.SetStringAsync(key, json, options, ct);
            logger.LogDebug($"Cache set: {key}");
        }

        catch (Exception ex)
        {
            logger.LogWarning($"Cahce write failed: {ex.Message}", key);
        }
    }


    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        try
        {
            await cache.RemoveAsync(key, ct);
            logger.LogDebug("Cache remove: {Key}", key);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Cache remove failed: {Key}", key);
        }
    }
}
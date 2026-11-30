using OnlineShop.Infrastructure.Cache;
namespace OnlineShop.Implementations.ICache;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default); // получить кэш
    Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default); // положить кэш
    Task RemoveAsync(string key, CancellationToken ct = default); // удалить кэш
}
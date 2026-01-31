using MiniLibrary.Application.Services;

namespace MiniLibrary.Infrastructure.Services;

/// <summary>
/// Singleton in-memory cache using Dictionary. Per requirements: do NOT use IMemoryCache.
/// Key: string, Value: object with expiration.
/// </summary>
public class InMemoryCacheService : ICacheService
{
    private readonly Dictionary<string, CacheEntry> _cache = new();
    private readonly object _lock = new();

    public void Set<T>(string key, T value, TimeSpan duration)
    {
        lock (_lock)
        {
            _cache[key] = new CacheEntry
            {
                Value = value,
                ExpiresAt = DateTime.UtcNow.Add(duration)
            };
        }
    }

    public T? Get<T>(string key)
    {
        lock (_lock)
        {
            if (!_cache.TryGetValue(key, out var entry))
                return default;

            if (DateTime.UtcNow >= entry.ExpiresAt)
            {
                _cache.Remove(key);
                return default;
            }

            return (T?)entry.Value;
        }
    }

    public void Remove(string key)
    {
        lock (_lock)
        {
            _cache.Remove(key);
        }
    }

    private class CacheEntry
    {
        public object? Value { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}

namespace MiniLibrary.Application.Services;

/// <summary>
/// Simple in-memory cache (Singleton). Do NOT use IMemoryCache per requirements.
/// Uses Dictionary with expiration support.
/// </summary>
public interface ICacheService
{
    void Set<T>(string key, T value, TimeSpan duration);
    T? Get<T>(string key);
    void Remove(string key);
}

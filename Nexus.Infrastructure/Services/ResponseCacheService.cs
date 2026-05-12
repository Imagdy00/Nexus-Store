using System.Text.Json;
using Nexus.Domain.Interfaces;
using StackExchange.Redis;

namespace Nexus.Infrastructure.Services;

public class ResponseCacheService : IResponseCacheService
{
    private readonly IDatabase _database;

    // احتفظنا بالـ ConnectionMultiplexer عشان نقدر نوصل للسيرفر ونجيب منه الـ Keys
    private readonly IConnectionMultiplexer _redis;

    public ResponseCacheService(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
        _redis = redis;
    }

    public async Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive)
    {
        if (response == null) return;
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var serializedResponse = JsonSerializer.Serialize(response, options);
        await _database.StringSetAsync(cacheKey, serializedResponse, timeToLive);
    }

    public async Task<string?> GetCachedResponseAsync(string cacheKey)
    {
        var cachedResponse = await _database.StringGetAsync(cacheKey);
        if (cachedResponse.IsNullOrEmpty) return null;
        return cachedResponse;
    }

    // الميثود الجديدة: بتمسح أي ملف كاش بيبدأ بنمط معين (مثلاً كل ما يخص المنتجات)
    public async Task RemoveCacheByPatternAsync(string pattern)
    {
        var server = _redis.GetServer(_redis.GetEndPoints().First());
        // بيبحث عن أي Key جواه الـ pattern (زي /api/products)
        var keys = server.Keys(pattern: $"*{pattern}*").ToArray();

        if (keys.Any())
        {
            await _database.KeyDeleteAsync(keys);
        }
    }
}
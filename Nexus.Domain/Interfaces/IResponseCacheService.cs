using System;
using System.Threading.Tasks;

namespace Nexus.Domain.Interfaces;

public interface IResponseCacheService
{
    Task CacheResponseAsync(string cacheKey, object response, TimeSpan timeToLive);
    Task<string?> GetCachedResponseAsync(string cacheKey);
    // الميثود الجديدة اللي هنمسح بيها الكاش
    Task RemoveCacheByPatternAsync(string pattern);
}
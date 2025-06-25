using StackExchange.Redis;
using vibematch_api.Interfaces;

namespace vibematch_api.Services;

public class CacheService(IConnectionMultiplexer redis) : ICacheService
{
    private readonly IDatabase _db = redis.GetDatabase();
    
    public Task<string?> GetAccessTokenAsync(Guid userId)
    {
        return _db.StringGetAsync($"spotify_access_token:{userId}")
            .ContinueWith(t => t.Result.HasValue ? t.Result.ToString() : null);
    }

    public Task SetAccessTokenAsync(Guid userId, string accessToken, TimeSpan ttl)
    {
        return _db.StringSetAsync($"spotify_access_token:{userId}", accessToken, ttl);
    }
}
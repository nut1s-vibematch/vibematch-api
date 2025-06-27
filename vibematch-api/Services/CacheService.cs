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

    public async Task<HashSet<string>> GetShownTrackIdsAsync(Guid userId)
    {
        var values = await _db.SetMembersAsync($"shown_tracks:{userId}");
        return values.Select(v => v.ToString()).ToHashSet();
    }

    public async Task AddShownTrackIdsAsync(Guid userId, IEnumerable<string> trackIds, TimeSpan ttl)
    {
        var key = $"shown_tracks:{userId}";
        var redisValues = trackIds.Select(id => (RedisValue)id).ToArray();
        
        await _db.SetAddAsync(key, redisValues);
        
        await _db.KeyExpireAsync(key, ttl);
    }
}
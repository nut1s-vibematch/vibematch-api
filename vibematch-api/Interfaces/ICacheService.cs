namespace vibematch_api.Interfaces;

public interface ICacheService
{
    Task<string?> GetAccessTokenAsync(Guid userId);
    Task SetAccessTokenAsync(Guid userId, string accessToken, TimeSpan ttl);
}
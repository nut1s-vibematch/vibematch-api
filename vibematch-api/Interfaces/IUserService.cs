using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IUserService
{
    Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken);
    Task<User?> GetByIdAsync(Guid id);
    Task UpdateAsync(User user);
}
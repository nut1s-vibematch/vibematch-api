using vibematch_api.DTOs;
using vibematch_api.Models;
using vibematch_api.Serializers;

namespace vibematch_api.Interfaces;

public interface IUserService
{
    Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken);
    Task<User?> GetByIdAsync(Guid id);
    Task<bool> UpdateProfileAsync(Guid userId, UpdateUserProfileDto dto);
    Task<bool> UpdateLocationAsync(Guid userId, float latitude, float longitude);
}
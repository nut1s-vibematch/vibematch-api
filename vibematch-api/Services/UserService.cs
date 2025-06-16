using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Services;

public class UserService : IUserService
{
    public async Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.SpotifyId == spotifyUser.Id);

        if (user == null)
        {
            user = new User
            {
                SpotifyId = spotifyUser.Id,
                Email = spotifyUser.Email,
                DisplayName = spotifyUser.DisplayName,
                EncryptedRefreshToken = encryptedRefreshToken
            };
            _db.Users.Add(user);
        }
        else
        {
            user.EncryptedRefreshToken = encryptedRefreshToken;
            user.DisplayName = spotifyUser.DisplayName;
            user.Email = spotifyUser.Email;
        }

        await _db.SaveChangesAsync();
        return user;
    }
}
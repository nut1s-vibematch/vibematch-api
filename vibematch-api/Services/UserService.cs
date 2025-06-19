using Microsoft.EntityFrameworkCore;
using vibematch_api.Database;
using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Services;

public class UserService(ApplicationDbContext db) : IUserService
{
    public async Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.SpotifyId == spotifyUser.Id);

        if (user == null)
        {
            user = new User
            {
                SpotifyId = spotifyUser.Id,
                Email = spotifyUser.Email,
                DisplayName = spotifyUser.DisplayName,
                EncryptedRefreshToken = encryptedRefreshToken
            };
            db.Users.Add(user);
        }
        else
        {
            user.EncryptedRefreshToken = encryptedRefreshToken;
            user.DisplayName = spotifyUser.DisplayName;
            user.Email = spotifyUser.Email;
        }

        await db.SaveChangesAsync();
        return user;
    }
    
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await db.Users.FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task UpdateAsync(User user)
    {
        db.Users.Update(user);
        await db.SaveChangesAsync();
    }
}
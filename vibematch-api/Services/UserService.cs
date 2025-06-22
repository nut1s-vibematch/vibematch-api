using Microsoft.EntityFrameworkCore;
using vibematch_api.Database;
using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Services;

public class UserService(ApplicationDbContext db) : IUserService
{
    public async Task<User> CreateOrUpdateSpotifyUserAsync(SpotifyUser spotifyUser, string encryptedRefreshToken)
    {
        var user = await db.Users
            .Include(u => u.Images)
            .Include(u => u.Bio)
            .FirstOrDefaultAsync(u => u.SpotifyId == spotifyUser.Id);

        var newImages = spotifyUser.Images?.Select(img => new UserImage
        {
            Url = img.Url,
            Height = img.Height,
            Width = img.Width
        }).ToList() ?? [];

        if (user == null)
        {
            user = new User
            {
                SpotifyId = spotifyUser.Id,
                DisplayName = spotifyUser.DisplayName,
                Email = spotifyUser.Email,
                Images = newImages,
                EncryptedRefreshToken = encryptedRefreshToken
            };
            db.Users.Add(user);
        }
        else
        {
            user.EncryptedRefreshToken = encryptedRefreshToken;
            user.DisplayName = spotifyUser.DisplayName;
            user.Email = spotifyUser.Email;

            if (newImages.Count > 0)
            {
                user.Images.Clear();
                user.Images.AddRange(newImages);
            }
        }

        await db.SaveChangesAsync();
        return user;
    }
    
    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await db.Users
            .Include(u => u.Images)
            .FirstOrDefaultAsync(u => u.Id == id);
    }
}
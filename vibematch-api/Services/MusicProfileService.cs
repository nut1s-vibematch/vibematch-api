using Microsoft.EntityFrameworkCore;
using vibematch_api.Database;
using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Services;

public class MusicProfileService(ApplicationDbContext db) : IMusicProfileService
{
    public async Task<MusicProfile?> GetByUserIdAsync(Guid userId)
    {
        return await db.MusicProfiles
            .Include(p => p.Genres)
            .Include(p => p.TopArtists)
            .Include(p => p.TopTracks)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }
}
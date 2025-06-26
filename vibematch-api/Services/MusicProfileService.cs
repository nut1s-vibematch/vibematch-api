using Microsoft.EntityFrameworkCore;
using vibematch_api.Database;
using vibematch_api.Enums;
using vibematch_api.Exceptions;
using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Services;

public class MusicProfileService(ApplicationDbContext db,
    ISpotifyService spotifyService, ICacheService cache) : IMusicProfileService
{
    public async Task<MusicProfile?> GetByUserIdAsync(Guid userId)
    {
        return await db.MusicProfiles
            .AsSplitQuery()
            .Include(p => p.Genres)
            .Include(p => p.TopArtists).ThenInclude(a => a.Images)
            .Include(p => p.TopTracks).ThenInclude(t => t.Artists).ThenInclude(a => a.Images)
            .Include(p => p.TopTracks).ThenInclude(t => t.AlbumImages)
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }
    
    public async Task<RefreshResult> RefreshProfileAsync(Guid userId)
    {
        try
        {
            var accessToken = await cache.GetAccessTokenAsync(userId);

            if (accessToken == null)
                return RefreshResult.NoAccessToken;

            var topArtists = await spotifyService.GetTopArtistsAsync(accessToken);
            var topTracks = await spotifyService.GetTopTracksAsync(accessToken);

            if (topArtists == null || topTracks == null)
                return RefreshResult.InsufficientScope;

            var genres = topArtists
                .SelectMany(a => a.Genres)
                .Distinct()
                .Take(10)
                .ToList();
            
            var existingProfile = await db.MusicProfiles
                .AsSplitQuery()
                .Include(p => p.Genres)
                .Include(p => p.TopArtists)
                .Include(p => p.TopTracks).ThenInclude(t => t.Artists)
                .Include(p => p.TopTracks).ThenInclude(t => t.AlbumImages)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            var user = await db.Users.FindAsync(userId) ?? throw new Exception("User not found");

            if (existingProfile == null)
            {
                existingProfile = new MusicProfile
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    User = user,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await db.MusicProfiles.AddAsync(existingProfile);
            }
            else
            {
                existingProfile.Genres.Clear();
                existingProfile.TopArtists.Clear();
                
                existingProfile.TopTracks.Clear();
            }
            
            var existingArtists = await db.Artists
                .Include(a => a.Images)
                .ToListAsync();
            
            var allGenres = await db.Genres.ToListAsync();
            var profileGenres = new List<Genre>();

            foreach (var genreName in genres)
            {
                var genre = allGenres.FirstOrDefault(g => g.Name == genreName);
                if (genre == null)
                {
                    genre = new Genre
                    {
                        Id = Guid.NewGuid(),
                        Name = genreName
                    };
                    db.Genres.Add(genre);
                    allGenres.Add(genre);
                }
                profileGenres.Add(genre);
            }

            existingProfile.Genres = profileGenres;
            
            existingProfile.TopArtists = topArtists.Select(a => GetOrCreateArtist(
                a.Name,
                a.Images.Select(img => new Image
                {
                    Url = img.Url,
                    Height = img.Height,
                    Width = img.Width
                }).ToList()
            )).ToList();
            
            var profileTracks = topTracks.Select(t =>
            {
                var artists = t.Artists.Select(artist =>
                    GetOrCreateArtist(artist.Name, [])
                ).ToList();

                var track = new Track
                {
                    Id = Guid.NewGuid(),
                    Title = t.Name,
                    Artists = artists,
                    AlbumImages = t.Album.Images.Select(img => new Image
                    {
                        Url = img.Url,
                        Height = img.Height,
                        Width = img.Width
                    }).ToList(),
                    Profiles = { existingProfile }
                };
                return track;
            }).ToList();

            existingProfile.TopTracks = profileTracks;

            await db.SaveChangesAsync();

            return RefreshResult.Success;
            
            Artist GetOrCreateArtist(string name, List<Image> images)
            {
                var artist = existingArtists.FirstOrDefault(a => a.Name == name);
                if (artist != null)
                    return artist;

                artist = new Artist
                {
                    Name = name,
                    Images = images
                };

                existingArtists.Add(artist);
                db.Artists.Add(artist);
                return artist;
            }
        }
        catch (SpotifyRateLimitException)
        {
            return RefreshResult.RateLimited;
        }
        catch
        {
            return RefreshResult.Error;
        }
    }
}
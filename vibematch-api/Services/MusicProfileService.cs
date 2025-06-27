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

            var existingTracks = await db.Tracks
                .Include(t => t.Artists)
                .Include(t => t.AlbumImages)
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
                a.SpotifyId,
                a.Name,
                a.Images.Select(img => new Image
                {
                    Url = img.Url,
                    Height = img.Height,
                    Width = img.Width
                }).ToList()
            )).ToList();

            var profileTracks = new List<Track>();

            foreach (var t in topTracks)
            {
                var existingTrack = existingTracks.FirstOrDefault(et => et.SpotifyId == t.SpotifyId);
                if (existingTrack != null)
                {
                    existingTrack.Title = t.Name;
                    existingTrack.AlbumImages.Clear();
                    foreach (var img in t.Album.Images.Select(img => new Image
                    {
                        Url = img.Url,
                        Height = img.Height,
                        Width = img.Width
                    }))
                    {
                        existingTrack.AlbumImages.Add(img);
                    }
                    existingTrack.Artists = t.Artists.Select(artist =>
                        GetOrCreateArtist(artist.SpotifyId, artist.Name, [])
                    ).ToList();

                    profileTracks.Add(existingTrack);
                }
                else
                {
                    var newTrack = new Track
                    {
                        Id = Guid.NewGuid(),
                        SpotifyId = t.SpotifyId,
                        Title = t.Name,
                        Artists = t.Artists.Select(artist =>
                            GetOrCreateArtist(artist.SpotifyId, artist.Name, [])
                        ).ToList(),
                        AlbumImages = t.Album.Images.Select(img => new Image
                        {
                            Url = img.Url,
                            Height = img.Height,
                            Width = img.Width
                        }).ToList()
                    };
                    db.Tracks.Add(newTrack);
                    existingTracks.Add(newTrack);
                    profileTracks.Add(newTrack);
                }
            }

            existingProfile.TopTracks = profileTracks;

            await db.SaveChangesAsync();

            return RefreshResult.Success;
            
            Artist GetOrCreateArtist(string spotifyId, string name, List<Image> images)
            {
                var artist = existingArtists.FirstOrDefault(a => a.SpotifyId == spotifyId);
                if (artist != null)
                {
                    artist.Name = name;

                    if (images.Count > 0)
                    {
                        artist.Images.Clear();
                        foreach (var img in images)
                        {
                            artist.Images.Add(img);
                        }
                    }
                    return artist;
                }

                artist = new Artist
                {
                    SpotifyId = spotifyId,
                    Name = name,
                    Images = images
                };

                db.Artists.Add(artist);
                existingArtists.Add(artist);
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
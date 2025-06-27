using vibematch_api.Exceptions;
using vibematch_api.Interfaces;
using vibematch_api.Models;
using vibematch_api.Serializers;

namespace vibematch_api.Services;

public class RecommendationService(ISpotifyService spotifyService, ICacheService cache) : IRecommendationService
{
    public async Task<List<Track>> GetRecommendationsAsync(
        Guid userId,
        List<string> seedGenres,
        MusicProfile existingProfile,
        int limit = 20)
    {
        var accessToken = await cache.GetAccessTokenAsync(userId);
        if (accessToken == null)
            throw new SpotifyUnauthorizedException();

        var existingTrackIds = existingProfile.TopTracks.Select(t => t.SpotifyId).ToHashSet();

        var userTopArtists = await spotifyService.GetTopArtistsAsync(accessToken);
        var userTopArtistIds = userTopArtists?.Select(a => a.SpotifyId).ToHashSet() ?? [];

        var recommendations = new List<Track>();
        
        foreach (var artistId in userTopArtistIds)
        {
            var topTracks = await spotifyService.GetArtistTopTracksAsync(accessToken, artistId);
            recommendations.AddRange(ConvertToDomainTracks(topTracks));
        }
        
        var distinctTracks = recommendations
            .GroupBy(t => t.SpotifyId)
            .Select(g => g.First())
            .Where(t => !existingTrackIds.Contains(t.SpotifyId))
            .ToList();
        
        var shownIds = await cache.GetShownTrackIdsAsync(userId);
        var notYetShownTracks = distinctTracks
            .Where(t => !shownIds.Contains(t.SpotifyId))
            .ToList();
        
        if (notYetShownTracks.Count == 0)
        {
            var randomGenreTracks = new List<Track>();

            foreach (var genre in seedGenres)
            {
                var genreTracks = await spotifyService.SearchTracksByGenreAsync(accessToken, genre, 20);
                randomGenreTracks.AddRange(ConvertToDomainTracks(genreTracks));
            }

            var randomDistinct = randomGenreTracks
                .GroupBy(t => t.SpotifyId)
                .Select(g => g.First())
                .ToList();
            
            return randomDistinct
                .OrderBy(_ => Guid.NewGuid())
                .Take(limit)
                .ToList();
        }
        
        var notSavedTracks = new List<Track>();
        const int batchSize = 50;

        for (var i = 0; i < notYetShownTracks.Count; i += batchSize)
        {
            var batch = notYetShownTracks.Skip(i).Take(batchSize).ToList();
            var batchIds = batch.Select(t => t.SpotifyId).ToList();

            bool[] savedFlags;
            try
            {
                savedFlags = await spotifyService.CheckTracksSavedAsync(accessToken, batchIds);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("403"))
                    throw new SpotifyForbiddenException();
                if (ex.Message.Contains("429"))
                    throw new SpotifyRateLimitException();
                
                throw;
            }

            for (var j = 0; j < savedFlags.Length; j++)
            {
                if (!savedFlags[j])
                {
                    notSavedTracks.Add(batch[j]);
                }
            }
        }
        
        if (notSavedTracks.Count == 0)
        {
            var randomGenreTracks = new List<Track>();

            foreach (var genre in seedGenres)
            {
                var genreTracks = await spotifyService.SearchTracksByGenreAsync(accessToken, genre, 20);
                randomGenreTracks.AddRange(ConvertToDomainTracks(genreTracks));
            }

            var randomDistinct = randomGenreTracks
                .GroupBy(t => t.SpotifyId)
                .Select(g => g.First())
                .ToList();

            return randomDistinct
                .OrderBy(_ => Guid.NewGuid())
                .Take(limit)
                .ToList();
        }
        
        var finalList = notSavedTracks
            .OrderBy(_ => Guid.NewGuid())
            .Take(limit)
            .ToList();
        
        var idsToSave = finalList.Select(t => t.SpotifyId).ToList();
        await cache.AddShownTrackIdsAsync(userId, idsToSave, TimeSpan.FromHours(24));

        return finalList;
    }

    private static List<Track> ConvertToDomainTracks(List<SpotifyTrackItem> items)
    {
        var result = new List<Track>();
        foreach (var t in items)
        {
            result.Add(new Track
            {
                Id = Guid.NewGuid(),
                SpotifyId = t.SpotifyId,
                Title = t.Name,
                AlbumImages = t.Album.Images.Select(img => new Image
                {
                    Url = img.Url,
                    Width = img.Width,
                    Height = img.Height
                }).ToList(),
                Artists = t.Artists.Select(a => new Artist
                {
                    SpotifyId = a.SpotifyId,
                    Name = a.Name,
                    Images = []
                }).ToList()
            });
        }
        return result;
    }
}
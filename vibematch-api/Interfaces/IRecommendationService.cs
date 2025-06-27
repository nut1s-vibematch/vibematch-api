using vibematch_api.Models;

namespace vibematch_api.Interfaces;

public interface IRecommendationService
{
    Task<List<Track>> GetRecommendationsAsync(
        Guid userId,
        List<string> seedGenres,
        MusicProfile existingProfile,
        int limit = 20);
}
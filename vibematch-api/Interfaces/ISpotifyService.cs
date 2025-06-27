using vibematch_api.Serializers;

namespace vibematch_api.Interfaces;

public interface ISpotifyService
{
    Task<SpotifyTokenResponse?> ExchangeCodeForTokenAsync(string code);
    Task<SpotifyUser?> GetUserProfileAsync(string accessToken);
    Task<SpotifyTokenResponse?> RefreshAccessTokenAsync(string refreshToken);
    Task<List<SpotifyArtistItem>?> GetTopArtistsAsync(string accessToken);
    Task<List<SpotifyTrackItem>?> GetTopTracksAsync(string accessToken);
    Task<SpotifyTrackItem?> GetTrackAsync(string accessToken, string trackId);
    Task<List<SpotifyArtistItem>> GetRelatedArtistsAsync(string accessToken, string artistId);
    Task<List<SpotifyTrackItem>> GetArtistTopTracksAsync(string accessToken, string artistId);
    Task<List<SpotifyTrackItem>> SearchTracksByGenreAsync(string accessToken, string genre, int limit);
    Task<bool[]> CheckTracksSavedAsync(string accessToken, List<string> trackIds);
}
using vibematch_api.Serializers;

namespace vibematch_api.Interfaces;

public interface ISpotifyService
{
    Task<SpotifyTokenResponse?> ExchangeCodeForTokenAsync(string code);
    Task<SpotifyUser?> GetUserProfileAsync(string accessToken);
    Task<SpotifyTokenResponse?> RefreshAccessTokenAsync(string refreshToken);
    Task<List<SpotifyArtistItem>?> GetTopArtistsAsync(string accessToken);
    Task<List<SpotifyTrackItem>?> GetTopTracksAsync(string accessToken);

}
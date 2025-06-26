using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using vibematch_api.Interfaces;
using vibematch_api.Serializers;
using vibematch_api.Utils;

namespace vibematch_api.Services;

public class SpotifyService(IHttpClientFactory httpClientFactory, IOptions<SpotifySettings> settings) : ISpotifyService
{
    private readonly SpotifySettings _settings = settings.Value;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<SpotifyTokenResponse?> ExchangeCodeForTokenAsync(string code)
    {
        var client = httpClientFactory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Post, "https://accounts.spotify.com/api/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", code },
                { "redirect_uri", _settings.RedirectUri },
                { "client_id", _settings.ClientId },
                { "client_secret", _settings.ClientSecret }
            })
        };

        var response = await client.SendAsync(request);

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SpotifyTokenResponse>(json);
    }
    
    public async Task<SpotifyUser?> GetUserProfileAsync(string accessToken)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("https://api.spotify.com/v1/me");

        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<SpotifyUser>(json);
    }
    
    public async Task<SpotifyTokenResponse?> RefreshAccessTokenAsync(string refreshToken)
    {
        var client = httpClientFactory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Post, "https://accounts.spotify.com/api/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", refreshToken },
                { "client_id", _settings.ClientId },
                { "client_secret", _settings.ClientSecret }
            })
        };

        var response = await client.SendAsync(request);
        if (!response.IsSuccessStatusCode)
            return null;

        var json = await response.Content.ReadAsStringAsync();
        Console.WriteLine(json);
        return JsonSerializer.Deserialize<SpotifyTokenResponse>(json);
    }
    
    public async Task<List<SpotifyArtistItem>?> GetTopArtistsAsync(string accessToken)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("https://api.spotify.com/v1/me/top/artists?limit=20");
        if (!response.IsSuccessStatusCode)
            throw new Exception("Failed to fetch top artists");

        var contentStream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<SpotifyItemsWrapper<SpotifyArtistItem>>(contentStream, _jsonOptions);

        return wrapper?.Items ?? [];
    }
    
    public async Task<List<SpotifyTrackItem>?> GetTopTracksAsync(string accessToken)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync("https://api.spotify.com/v1/me/top/tracks?limit=20");
        if (!response.IsSuccessStatusCode)
            throw new Exception("Failed to fetch top tracks");

        var contentStream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<SpotifyItemsWrapper<SpotifyTrackItem>>(contentStream, _jsonOptions);

        return wrapper?.Items ?? [];
    }
}
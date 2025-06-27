using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Options;
using vibematch_api.Interfaces;
using vibematch_api.Serializers;
using vibematch_api.Utils;
using vibematch_api.Wrappers;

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
    
    public async Task<SpotifyTrackItem?> GetTrackAsync(string accessToken, string trackId)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync($"https://api.spotify.com/v1/tracks/{trackId}");
        if (!response.IsSuccessStatusCode)
            return null;

        var stream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<SpotifyTrackItem>(stream, _jsonOptions);
    }
    
    // не работает из-за политики Spotify
    public async Task<List<SpotifyArtistItem>> GetRelatedArtistsAsync(string accessToken, string artistId)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await client.GetAsync($"https://api.spotify.com/v1/artists/{artistId}/related-artists");
        if (!response.IsSuccessStatusCode)
            return [];

        var stream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<SpotifyItemsWrapper<SpotifyArtistItem>>(stream, _jsonOptions);

        return wrapper?.Items ?? [];
    }
    
    public async Task<List<SpotifyTrackItem>> GetArtistTopTracksAsync(string accessToken, string artistId)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        
        var response = await client.GetAsync($"https://api.spotify.com/v1/artists/{artistId}/top-tracks?market=ES");
        if (!response.IsSuccessStatusCode)
            return [];

        var stream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<SpotifyTracksWrapper<SpotifyTrackItem>>(stream, _jsonOptions);

        return wrapper?.Tracks ?? [];
    }
    
    public async Task<List<SpotifyTrackItem>> SearchTracksByGenreAsync(string accessToken, string genre, int limit)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var encodedGenre = Uri.EscapeDataString(genre);
        var url = $"https://api.spotify.com/v1/search?q=genre:%22{encodedGenre}%22&type=track&limit={limit}";

        var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            return [];

        var stream = await response.Content.ReadAsStreamAsync();
        var wrapper = await JsonSerializer.DeserializeAsync<SpotifySearchWrapper>(stream, _jsonOptions);

        return wrapper?.Tracks.Items ?? [];
    }
    
    public async Task<bool[]> CheckTracksSavedAsync(string accessToken, List<string> trackIds)
    {
        var client = httpClientFactory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var idsParam = string.Join(",", trackIds);
        var url = $"https://api.spotify.com/v1/me/tracks/contains?ids={idsParam}";

        var response = await client.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            throw new Exception("Failed to check saved tracks");

        var stream = await response.Content.ReadAsStreamAsync();
        var result = await JsonSerializer.DeserializeAsync<bool[]>(stream, _jsonOptions);

        return result ?? [];
    }
}
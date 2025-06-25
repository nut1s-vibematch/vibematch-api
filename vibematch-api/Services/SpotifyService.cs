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
}
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using vibematch_api.Interfaces;
using vibematch_api.Utils;

namespace vibematch_api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IOptions<SpotifySettings> spotifySettings, ISpotifyService spotifyService,
    ICryptoService cryptoService, IUserService userService, IJwtService jwtService) : ControllerBase
{
    private readonly SpotifySettings _spotifySettings = spotifySettings.Value;
    
    [HttpGet("login")]
    [Produces("application/json")]
    [ProducesResponseType(302)]
    [ProducesResponseType(500)]
    public IActionResult Login()
    {
        try
        {
            var state = Guid.NewGuid().ToString();
            var isDev = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Development";
            
            Response.Cookies.Append("spotify_auth_state", state, new CookieOptions
            {
                HttpOnly = true,
                Secure = !isDev,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(10)
            });

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["client_id"] = _spotifySettings.ClientId;
            query["response_type"] = "code";
            query["redirect_uri"] = _spotifySettings.RedirectUri;
            query["scope"] = "user-top-read user-read-email user-read-private";
            query["state"] = state;

            var url = $"https://accounts.spotify.com/authorize?{query}";

            Console.WriteLine("STATE: " + state);
            return Redirect(url);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
    
    [HttpGet("callback")]
    [Produces("application/json")]
    [ProducesResponseType(200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(500)]
    public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
    {
        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
            return BadRequest("Code or state is missing");

        Console.WriteLine("COOKIE: " + Request.Cookies["spotify_auth_state"]);
        if (!Request.Cookies.TryGetValue("spotify_auth_state", out var storedState) || storedState != state)
            return BadRequest("Invalid state");
        
        Response.Cookies.Delete("spotify_auth_state");

        try
        {
            var tokenResponse = await spotifyService.ExchangeCodeForTokenAsync(code);

            if (tokenResponse == null)
                return Unauthorized("Failed to exchange code for token");

            var spotifyUser = await spotifyService.GetUserProfileAsync(tokenResponse.AccessToken);

            if (spotifyUser == null)
                return Unauthorized("Failed to retrieve user profile");

            var encryptedRefresh = cryptoService.Encrypt(tokenResponse.RefreshToken);

            var user = await userService.CreateOrUpdateSpotifyUserAsync(spotifyUser, encryptedRefresh);

            var jwt = jwtService.GenerateJwt(user);

            return Ok(new { token = jwt });
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
}
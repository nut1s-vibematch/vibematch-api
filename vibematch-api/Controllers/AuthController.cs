using System.Security.Claims;
using System.Web;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using vibematch_api.DTOs;
using vibematch_api.Interfaces;
using vibematch_api.Utils;

namespace vibematch_api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IOptions<SpotifySettings> spotifySettings, ISpotifyService spotifyService,
    ICryptoService cryptoService, IUserService userService, IJwtService jwtService, 
    IMapper mapper, ICacheService cacheService) : ControllerBase
{
    private readonly SpotifySettings _spotifySettings = spotifySettings.Value;
    
    [HttpGet("login")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(void),302)]
    [ProducesResponseType(typeof(Response), 500)]
    public IActionResult Login()
    {
        try
        {
            var state = Guid.NewGuid().ToString();
            
            Response.Cookies.Append("spotify_auth_state", state, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddMinutes(10)
            });

            var query = HttpUtility.ParseQueryString(string.Empty);
            query["client_id"] = _spotifySettings.ClientId;
            query["response_type"] = "code";
            query["redirect_uri"] = _spotifySettings.RedirectUri;
            query["scope"] = "user-top-read user-read-email user-read-private user-library-read";
            query["state"] = state;

            var url = $"https://accounts.spotify.com/authorize?{query}";

            // Console.WriteLine("STATE: " + state);
            return Redirect(url);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
    
    [HttpGet("callback")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [Produces("application/json")]
    [ProducesResponseType(typeof(TokenResponse), 200)]
    [ProducesResponseType(typeof(Response), 400)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
    {
        if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(state))
            return BadRequest("Code or state is missing");

        // Console.WriteLine("COOKIE: " + Request.Cookies["spotify_auth_state"]);
        if (!Request.Cookies.TryGetValue("spotify_auth_state", out var storedState) || storedState != state)
            return BadRequest("Invalid state");
        
        Response.Cookies.Delete("spotify_auth_state");

        try
        {
            var tokenResponse = await spotifyService.ExchangeCodeForTokenAsync(code);

            if (tokenResponse == null)
                return Unauthorized();

            var spotifyUser = await spotifyService.GetUserProfileAsync(tokenResponse.AccessToken);

            if (spotifyUser == null)
                return Unauthorized();
            
            var encryptedRefresh = cryptoService.Encrypt(tokenResponse.RefreshToken!);

            var user = await userService.CreateOrUpdateSpotifyUserAsync(spotifyUser, encryptedRefresh);
            
            await cacheService.SetAccessTokenAsync(user.Id, tokenResponse.AccessToken, TimeSpan.FromHours(1));

            var jwt = jwtService.GenerateJwt(user);

            return Ok(new TokenResponse { Token = jwt });
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
    
    [Authorize]
    [HttpPost("refresh")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(TokenResponse), 200)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),403)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> RefreshAccessToken()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await userService.GetByIdAsync(Guid.Parse(userId));
            if (user == null)
                return Unauthorized();

            if (string.IsNullOrEmpty(user.EncryptedRefreshToken))
                return Forbid();

            var refreshToken = cryptoService.Decrypt(user.EncryptedRefreshToken);

            var tokenResponse = await spotifyService.RefreshAccessTokenAsync(refreshToken);
            
            if (tokenResponse == null || string.IsNullOrEmpty(tokenResponse.AccessToken))
                return Unauthorized();
            
            var spotifyUser = await spotifyService.GetUserProfileAsync(tokenResponse.AccessToken);

            if (spotifyUser == null)
                return Unauthorized();

            if (!string.IsNullOrEmpty(tokenResponse.RefreshToken))
            {
                user.EncryptedRefreshToken = cryptoService.Encrypt(tokenResponse.RefreshToken);
                await userService.CreateOrUpdateSpotifyUserAsync(spotifyUser, user.EncryptedRefreshToken);
            }
            
            await cacheService.SetAccessTokenAsync(user.Id, tokenResponse.AccessToken, TimeSpan.FromHours(1));

            var newJwt = jwtService.GenerateJwt(user);

            return Ok(new TokenResponse { Token = newJwt });
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
    
    [Authorize]
    [HttpGet("me")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(UserDto), 200)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),404)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> GetCurrentUser()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await userService.GetByIdAsync(Guid.Parse(userId));
            if (user == null)
                return NotFound();

            var dto = mapper.Map<UserDto>(user);

            return Ok(dto);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
}
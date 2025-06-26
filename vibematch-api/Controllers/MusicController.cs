using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vibematch_api.DTOs;
using vibematch_api.Enums;
using vibematch_api.Interfaces;
using vibematch_api.Utils;

namespace vibematch_api.Controllers;

[ApiController]
[Route("api/music")]
public class MusicController(IMapper mapper, IMusicProfileService musicService) : ControllerBase
{
    [HttpGet("profile")]
    [Authorize]
    [ProducesResponseType(typeof(MusicProfileDto), 200)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),404)]
    [ProducesResponseType(typeof(Response),500)]
    public async Task<IActionResult> Get()
    {
        try
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            var profile = await musicService.GetByUserIdAsync(userId);
            if (profile == null)
                return NotFound();

            var dto = mapper.Map<MusicProfileDto>(profile);
            return Ok(dto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal Server Error: {ex}");
        }
    }
    
    [HttpPost("profile/refresh")]
    [Authorize]
    [ProducesResponseType(typeof(void), 200)]
    [ProducesResponseType(typeof(void), 401)]
    [ProducesResponseType(typeof(void), 403)]
    [ProducesResponseType(typeof(void), 429)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> RefreshMusicProfile()
    {
        try
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdStr, out var userId))
                return Unauthorized();

            var result = await musicService.RefreshProfileAsync(userId);
            return result switch
            {
                RefreshResult.Success => Ok(),
                RefreshResult.NoAccessToken => Unauthorized(),
                RefreshResult.InsufficientScope => Forbid(),
                RefreshResult.RateLimited => StatusCode(429),
                _ => StatusCode(500, "Internal Server Error")
            };
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
}
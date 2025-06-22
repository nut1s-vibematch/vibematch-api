using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vibematch_api.DTOs;
using vibematch_api.Interfaces;
using vibematch_api.Models;

namespace vibematch_api.Controllers;

[ApiController]
[Route("api/profile")]
public class ProfileController(IUserService userService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(UserProfileDto), 200)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),404)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> GetProfile()
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var user = await userService.GetByIdAsync(Guid.Parse(userId));
            if (user == null)
                return NotFound();

            var profile = mapper.Map<UserProfileDto>(user);
            return Ok(profile);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
}
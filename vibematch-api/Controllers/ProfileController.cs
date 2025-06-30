using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using vibematch_api.DTOs;
using vibematch_api.Interfaces;
using vibematch_api.Utils;

namespace vibematch_api.Controllers;

[ApiController]
[Route("api/profile")]
public class ProfileController(IUserService userService, IMapper mapper) : ControllerBase
{
    [HttpGet]
    [Produces("application/json")]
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
    
    [HttpPut]
    [Produces("application/json")]
    [Authorize]
    [ProducesResponseType(typeof(void),200)]
    [ProducesResponseType(typeof(ValidationErrorResponse),400)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),404)]
    [ProducesResponseType(typeof(Response),500)]
    public async Task<IActionResult> UpdateProfile([FromForm] UpdateUserProfileDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdStr))
                return Unauthorized();

            var userId = Guid.Parse(userIdStr);
            var updatedUser = await userService.UpdateProfileAsync(userId, dto);

            if (updatedUser == false)
                return NotFound();

            return Ok();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Internal Server Error");
        }
    }
    
    [HttpPost("location")]
    [Produces("application/json")]
    [Authorize]
    [ProducesResponseType(typeof(void),200)]
    [ProducesResponseType(typeof(ValidationErrorResponse), 400)]
    [ProducesResponseType(typeof(void),401)]
    [ProducesResponseType(typeof(void),404)]
    [ProducesResponseType(typeof(Response), 500)]
    public async Task<IActionResult> UpdateLocation([FromBody] UpdateLocationDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var updated = await userService.UpdateLocationAsync(Guid.Parse(userId), dto.Latitude, dto.Longitude);
        if (!updated)
            return NotFound();

        return Ok();
    }
}
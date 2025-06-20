using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class UserDto
{
    [Required]
    public required Guid Id { get; set; }
    
    [Required]
    public required string SpotifyId { get; set; }
    
    public string? DisplayName { get; set; }
    
    public List<UserImageDto> Images { get; set; } = [];
}
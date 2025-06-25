using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class ArtistDto
{
    [Required]
    public required string Name { get; set; } = null!;
    
    [Required]
    public required string ImageUrl { get; set; } = null!;
}
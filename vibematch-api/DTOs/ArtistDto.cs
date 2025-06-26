using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class ArtistDto
{
    [Required]
    public required string Name { get; set; } = null!;

    [Required]
    public required List<ImageDto> Images { get; set; } = [];
}
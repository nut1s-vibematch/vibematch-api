using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class TrackDto
{
    [Required]
    public required string Title { get; set; } = null!;

    [Required]
    public required List<string> ArtistNames { get; set; } = [];

    [Required]
    public required List<ImageDto> AlbumImages { get; set; } = [];
}
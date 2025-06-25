using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class TrackDto
{
    [Required]
    public required string Title { get; set; } = null!;
    
    [Required]
    public required string ArtistName { get; set; } = null!;
    
    [Required]
    public required string AlbumImageUrl { get; set; } = null!;
}
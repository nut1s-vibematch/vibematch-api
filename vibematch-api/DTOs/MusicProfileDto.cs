using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class MusicProfileDto
{
    [Required]
    public required List<string> Genres { get; set; } = [];
    
    [Required]
    public required List<ArtistDto> TopArtists { get; set; } = [];
    
    [Required]
    public required List<TrackDto> TopTracks { get; set; } = [];
}
using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class RecomendationDto
{
    [Required]
    public required int Total { get; set; }
    
    [Required]
    public required List<TrackDto> Tracks { get; set; } = [];
}
using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class MusicProfile
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public List<Genre> Genres { get; set; } = [];
    public List<Artist> TopArtists { get; set; } = [];
    public List<Track> TopTracks { get; set; } = [];

    
    [Required]
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Required]
    public required DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    
    [Required]
    public required Guid UserId { get; set; }
    
    [Required]
    public required User User { get; set; }
}
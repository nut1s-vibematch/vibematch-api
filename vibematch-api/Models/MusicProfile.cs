using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class MusicProfile
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public List<MusicGenre> Genres { get; set; } = [];
    public List<TopArtist> TopArtists { get; set; } = [];
    public List<TopTrack> TopTracks { get; set; } = [];

    [Required]
    public required DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [Required]
    public required DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    [Required]
    public required Guid UserId { get; set; }
    
    [Required]
    public required User User { get; set; }
}
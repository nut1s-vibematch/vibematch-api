using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class TopTrack
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public required string Title { get; set; } = null!;

    [Required] 
    public required string ArtistName { get; set; } = null!;

    [Required] 
    public required string AlbumImageUrl { get; set; } = null!;
    
    [Required]
    public required MusicProfile? Profile { get; set; }
}
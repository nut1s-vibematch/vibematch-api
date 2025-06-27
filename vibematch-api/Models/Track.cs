using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class Track
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(128)]
    public required string SpotifyId { get; set; } = null!;

    [Required]
    public required string Title { get; set; } = null!;

    [Required]
    public required List<Artist> Artists { get; set; } = [];

    [Required]
    public required List<Image> AlbumImages { get; set; } = [];

    public List<MusicProfile> Profiles { get; set; } = [];
}
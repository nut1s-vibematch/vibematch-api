using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class TopArtist
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public required string Name { get; set; } = null!;

    [Required] 
    public required string ImageUrl { get; set; } = null!;
    
    [Required]
    public required MusicProfile? Profile { get; set; }
}
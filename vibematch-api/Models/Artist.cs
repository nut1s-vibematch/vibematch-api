using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class Artist
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(128)]
    public required string SpotifyId { get; set; } = null!;

    [Required]
    public required string Name { get; set; } = null!;

    public List<Image> Images { get; set; } = [];
}
using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class Genre
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public required string Name { get; set; } = null!;
    
    public List<MusicProfile> Profiles { get; set; } = [];
}
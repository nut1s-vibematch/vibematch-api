using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class Image
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Url]
    public required string Url { get; set; } = null!;

    public int? Height { get; set; }
    public int? Width { get; set; }
    
    public Artist? Artist { get; set; }
    public Track? Track { get; set; }
}
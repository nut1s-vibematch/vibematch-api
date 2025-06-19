using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class UserImageDto
{
    [Required]
    public required string Url { get; set; } = null!;
    
    public int? Height { get; set; }
    public int? Width { get; set; }
}
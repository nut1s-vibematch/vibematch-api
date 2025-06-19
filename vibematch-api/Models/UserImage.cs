using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class UserImage
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Url]
    public required string Url { get; set; } = null!;

    public int? Height { get; set; }
    public int? Width { get; set; }

    [Required]
    public User User { get; set; } = null!;
}
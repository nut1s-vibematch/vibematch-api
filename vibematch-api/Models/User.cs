using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class User
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(128)]
    public required string SpotifyId { get; set; } = null!;
    
    [StringLength(100)]
    public string? DisplayName { get; set; }
    
    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }
    
    public List<UserImage> Images { get; set; } = [];
    
    [Required]
    public required string EncryptedRefreshToken { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
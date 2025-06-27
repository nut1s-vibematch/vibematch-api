using System.ComponentModel.DataAnnotations;
using vibematch_api.Enums;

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
    
    [Range(16, 120)]
    public int? Age { get; set; }
    
    [StringLength(32)]
    public Gender? Gender { get; set; }
    
    [StringLength(64)]
    public Status? Status { get; set; }
    
    [StringLength(64)]
    public MatchIntent? MatchIntent { get; set; }
    
    [StringLength(128)]
    public string? City { get; set; }
    
    [Range(-90, 90, ErrorMessage = "Latitude should be between -90 and 90")]
    public float Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude should be between -180 to 180")]
    public float Longitude { get; set; }
    
    public List<UserBioFact> Bio { get; set; } = [];
    
    public List<UserImage> Images { get; set; } = [];
    
    public MusicProfile? MusicProfile { get; set; }
    
    [Required]
    public required string EncryptedRefreshToken { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
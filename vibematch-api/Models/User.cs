namespace vibematch_api.Models;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string SpotifyId { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string? Email { get; set; }

    public string EncryptedRefreshToken { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
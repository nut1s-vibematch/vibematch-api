using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyUser
{
    [Required]
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [Required]
    [JsonPropertyName("display_name")]
    public required string DisplayName { get; set; }

    [Required]
    [JsonPropertyName("email")]
    public required string Email { get; set; }

    [JsonPropertyName("images")]
    public List<SpotifyImage>? Images { get; set; }

    [Required]
    [JsonPropertyName("country")]
    public required string Country { get; set; }

    [Required]
    [JsonPropertyName("product")]
    public required string Product { get; set; }
}
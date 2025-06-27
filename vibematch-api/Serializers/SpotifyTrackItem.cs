using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyTrackItem
{
    [Required]
    [JsonPropertyName("id")]
    public required string SpotifyId { get; set; }
    
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("artists")]
    public List<SpotifySimpleArtist> Artists { get; set; } = [];

    [JsonPropertyName("album")]
    public SpotifyAlbum Album { get; set; } = new();
}
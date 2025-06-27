using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifySimpleArtist
{
    [JsonPropertyName("id")]
    public required string SpotifyId { get; set; }
    
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }
}
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifySimpleArtist
{
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }
}
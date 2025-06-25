using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyImage
{
    [Required]
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    [JsonPropertyName("height")]
    public int? Height { get; set; }
    [JsonPropertyName("width")]
    public int? Width { get; set; }
}
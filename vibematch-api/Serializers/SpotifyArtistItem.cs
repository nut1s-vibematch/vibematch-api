using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyArtistItem
{
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("genres")]
    public List<string> Genres { get; set; } = [];

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; } = [];
}
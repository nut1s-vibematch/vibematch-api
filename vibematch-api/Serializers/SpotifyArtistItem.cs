using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyArtistItem
{
    [JsonPropertyName("id")]
    public required string SpotifyId { get; set; }
    [Required]
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("genres")]
    public List<string> Genres { get; set; } = [];

    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; } = [];
}
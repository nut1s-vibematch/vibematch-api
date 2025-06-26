using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyAlbum
{
    [JsonPropertyName("images")]
    public List<SpotifyImage> Images { get; set; } = [];
}
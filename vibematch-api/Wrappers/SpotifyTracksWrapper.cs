using System.Text.Json.Serialization;
using vibematch_api.Serializers;

namespace vibematch_api.Wrappers;

public class SpotifyTracksWrapper<T>
{
    [JsonPropertyName("tracks")]
    public List<T> Tracks { get; set; } = [];
}
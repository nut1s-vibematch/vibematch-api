using System.Text.Json.Serialization;
using vibematch_api.Serializers;

namespace vibematch_api.Wrappers;

public class SpotifySearchWrapper
{
    [JsonPropertyName("tracks")]
    public SpotifyItemsWrapper<SpotifyTrackItem> Tracks { get; set; } = new();
}
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace vibematch_api.Serializers;

public class SpotifyRecommendationsResponse
{
    [Required]
    [JsonPropertyName("tracks")]
    public required List<SpotifyTrackItem> Tracks { get; set; } = [];
}
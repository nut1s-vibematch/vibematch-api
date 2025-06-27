using System.Text.Json.Serialization;

namespace vibematch_api.Wrappers;

public class SpotifyItemsWrapper<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = [];
}
using System.Text.Json.Serialization;

namespace vibematch_api.Utils;

public class SpotifyItemsWrapper<T>
{
    [JsonPropertyName("items")]
    public List<T> Items { get; set; } = [];
}
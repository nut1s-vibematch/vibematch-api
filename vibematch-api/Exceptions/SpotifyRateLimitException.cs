namespace vibematch_api.Exceptions;

public class SpotifyRateLimitException : Exception
{
    public SpotifyRateLimitException() : base("Spotify request limit has been exceeded") { }
}
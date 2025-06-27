namespace vibematch_api.Exceptions;

public class SpotifyApiException : Exception
{
    public SpotifyApiException(string message) : base(message) { }
}
namespace vibematch_api.Enums;

public enum RefreshResult
{
    Success,
    NoAccessToken,
    InsufficientScope,
    RateLimited,
    Error
}
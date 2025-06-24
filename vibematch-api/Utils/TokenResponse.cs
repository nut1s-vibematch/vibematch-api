using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Utils;

public class TokenResponse
{
    [Required]
    public required string Token { get; set; }
}
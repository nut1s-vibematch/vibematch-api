using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Utils;

public class ValidationErrorResponse
{
    [Required]
    public required string Message { get; set; }
    
    [Required]
    public required Dictionary<string,string[]> Errors { get; set; }
}
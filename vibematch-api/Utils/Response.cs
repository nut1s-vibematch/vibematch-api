using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Utils;

public class Response
{
    [Required]
    public required string Status { get; set; }
    
    [Required]
    public required string Message { get; set; }
}
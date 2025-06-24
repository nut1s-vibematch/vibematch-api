using System.ComponentModel.DataAnnotations;
using vibematch_api.Enums;

namespace vibematch_api.DTOs;

public class UpdateUserProfileDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? DisplayName { get; set; }

    [StringLength(128)]
    public string? City { get; set; }

    [Range(16, 120)]
    public int? Age { get; set; }

    public Gender? Gender { get; set; }
    public Status? Status { get; set; }
    public MatchIntent? MatchIntent { get; set; }

    public List<string>? Bio { get; set; }
    
    public List<IFormFile>? ImagesToUpload { get; set; }

    public List<string>? ImagesToDelete { get; set; }
}
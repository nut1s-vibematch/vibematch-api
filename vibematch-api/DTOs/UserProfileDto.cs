using vibematch_api.Enums;

namespace vibematch_api.DTOs;

public class UserProfileDto
{
    public string? DisplayName { get; set; }
    public string? Email { get; set; }
    public int? Age { get; set; }
    public Gender? Gender { get; set; }
    public Status? Status { get; set; }
    public MatchIntent? MatchIntent { get; set; }
    public string? City { get; set; }
    public List<UserBioFactDto> Bio { get; set; } = [];
    public List<UserImageDto> Images { get; set; } = [];
}
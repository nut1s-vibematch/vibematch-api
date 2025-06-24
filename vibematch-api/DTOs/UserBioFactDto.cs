using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class UserBioFactDto
{
    [Required]
    public required int Id { get; set; }

    [Required]
    [StringLength(255)]
    public required string Fact { get; set; }
}
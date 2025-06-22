using System.ComponentModel.DataAnnotations;

namespace vibematch_api.Models;

public class UserBioFact
{
    public int Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Fact { get; set; } = null!;

    [Required]
    public User User { get; set; } = null!;
}
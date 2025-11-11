using System.ComponentModel.DataAnnotations;

namespace PartneriApi.Models;

public class CreatePolicyDto
{
    [Required]
    public int PartnerId { get; set; }

    [Required]
    [StringLength(15, MinimumLength = 10)]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Policy amount must be greater than 0")]
    public decimal PolicyAmount { get; set; }
}

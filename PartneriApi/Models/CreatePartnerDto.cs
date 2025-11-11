using System.ComponentModel.DataAnnotations;

namespace PartneriApi.Models;

public class CreatePartnerDto
{
    [Required]
    [StringLength(255, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(255, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Address { get; set; }

    [Required]
    [RegularExpression(@"^\d{20}$", ErrorMessage = "Partner number must be exactly 20 digits")]
    public string PartnerNumber { get; set; } = string.Empty;

    [RegularExpression(@"^\d{11}$", ErrorMessage = "Croatian PIN must be exactly 11 digits")]
    public string? CroatianPIN { get; set; }

    [Required]
    [Range(1, 2, ErrorMessage = "Partner type must be 1 (Personal) or 2 (Legal)")]
    public int PartnerTypeId { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string CreateByUser { get; set; } = string.Empty;

    [Required]
    public bool IsForeign { get; set; }

    [StringLength(20, MinimumLength = 10)]
    public string? ExternalCode { get; set; }

    [Required]
    [RegularExpression(@"^[MFN]$", ErrorMessage = "Gender must be M, F, or N")]
    public string Gender { get; set; } = string.Empty;
}

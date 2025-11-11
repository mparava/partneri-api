namespace PartneriApi.Models;

public class PartnerSummary
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string PartnerNumber { get; set; } = string.Empty;
    public string? CroatianPIN { get; set; }
    public int PartnerTypeId { get; set; }
    public string PartnerTypeName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public string CreateByUser { get; set; } = string.Empty;
    public bool IsForeign { get; set; }
    public string? ExternalCode { get; set; }
    public string Gender { get; set; } = string.Empty;
    public int PolicyCount { get; set; }
    public decimal TotalPolicyAmount { get; set; }
    public bool IsHighRisk { get; set; }
}

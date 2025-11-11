using PartneriApi.Models;

namespace PartneriApi.Repositories;

public interface IPartnerRepository
{
    Task<IEnumerable<PartnerSummary>> GetAllPartnersAsync();
    Task<Partner?> GetPartnerByIdAsync(int id);
    Task<PartnerSummary?> GetPartnerSummaryByIdAsync(int id);
    Task<int> CreatePartnerAsync(CreatePartnerDto partner);
    Task<bool> ExternalCodeExistsAsync(string externalCode);
    Task<bool> PartnerNumberExistsAsync(string partnerNumber);
}

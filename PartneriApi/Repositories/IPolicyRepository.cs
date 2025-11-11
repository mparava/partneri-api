using PartneriApi.Models;

namespace PartneriApi.Repositories;

public interface IPolicyRepository
{
    Task<IEnumerable<Policy>> GetPoliciesByPartnerIdAsync(int partnerId);
    Task<int> CreatePolicyAsync(CreatePolicyDto policy);
}

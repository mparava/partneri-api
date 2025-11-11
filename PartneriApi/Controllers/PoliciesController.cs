using PartneriApi.Models;
using PartneriApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace PartneriApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PoliciesController : ControllerBase
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IPartnerRepository _partnerRepository;
    private readonly ILogger<PoliciesController> _logger;

    public PoliciesController(
        IPolicyRepository policyRepository,
        IPartnerRepository partnerRepository,
        ILogger<PoliciesController> logger)
    {
        _policyRepository = policyRepository;
        _partnerRepository = partnerRepository;
        _logger = logger;
    }

    [HttpGet("partner/{partnerId}")]
    public async Task<ActionResult<IEnumerable<Policy>>> GetPoliciesByPartner(int partnerId)
    {
        try
        {
            var partner = await _partnerRepository.GetPartnerByIdAsync(partnerId);
            if (partner == null)
            {
                return NotFound(new { error = "Partner not found" });
            }

            var policies = await _policyRepository.GetPoliciesByPartnerIdAsync(partnerId);
            return Ok(policies);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving policies for partner {PartnerId}", partnerId);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreatePolicy([FromBody] CreatePolicyDto policy)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var partner = await _partnerRepository.GetPartnerByIdAsync(policy.PartnerId);
            if (partner == null)
            {
                return BadRequest(new { error = "Partner not found" });
            }

            var policyId = await _policyRepository.CreatePolicyAsync(policy);
            return CreatedAtAction(nameof(GetPoliciesByPartner), new { partnerId = policy.PartnerId }, new { id = policyId });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating policy");
            return StatusCode(500, "Internal server error");
        }
    }
}

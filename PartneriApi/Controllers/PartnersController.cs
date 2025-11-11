using PartneriApi.Models;
using PartneriApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace PartneriApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartnersController : ControllerBase
{
    private readonly IPartnerRepository _partnerRepository;
    private readonly ILogger<PartnersController> _logger;

    public PartnersController(IPartnerRepository partnerRepository, ILogger<PartnersController> logger)
    {
        _partnerRepository = partnerRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PartnerSummary>>> GetAllPartners()
    {
        try
        {
            var partners = await _partnerRepository.GetAllPartnersAsync();
            return Ok(partners);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving partners");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PartnerSummary>> GetPartner(int id)
    {
        try
        {
            var partner = await _partnerRepository.GetPartnerSummaryByIdAsync(id);
            if (partner == null)
            {
                return NotFound();
            }
            return Ok(partner);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving partner {Id}", id);
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpPost]
    public async Task<ActionResult<int>> CreatePartner([FromBody] CreatePartnerDto partner)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!string.IsNullOrEmpty(partner.ExternalCode))
            {
                var externalCodeExists = await _partnerRepository.ExternalCodeExistsAsync(partner.ExternalCode);
                if (externalCodeExists)
                {
                    return BadRequest(new { error = "External code already exists" });
                }
            }

            var partnerNumberExists = await _partnerRepository.PartnerNumberExistsAsync(partner.PartnerNumber);
            if (partnerNumberExists)
            {
                return BadRequest(new { error = "Partner number already exists" });
            }

            var partnerId = await _partnerRepository.CreatePartnerAsync(partner);
            var createdPartner = await _partnerRepository.GetPartnerSummaryByIdAsync(partnerId);
            
            return CreatedAtAction(nameof(GetPartner), new { id = partnerId }, createdPartner);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating partner");
            return StatusCode(500, "Internal server error");
        }
    }
}

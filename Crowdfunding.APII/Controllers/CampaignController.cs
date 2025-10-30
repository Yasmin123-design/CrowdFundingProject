using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Crowdfunding.APII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaignController : ControllerBase
    {

        private readonly ICampaignService _campaignService;
        private readonly IAdminService _adminService;

        public CampaignController(ICampaignService campaignService,IAdminService adminService)
        {
            _campaignService = campaignService;
            _adminService = adminService;
        }


        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var campaigns = await _campaignService.GetAllActiveCampaignsForBackerAsync();
            return Ok(campaigns);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var campaign = await _campaignService.GetByIdAsync(id);
            if (campaign == null) return NotFound();
            return Ok(campaign);
        }

        [HttpGet("owner/{ownerId}")]
        public async Task<IActionResult> GetByOwner(string ownerId)
        {
            var campaigns = await _campaignService.GetByOwnerIdAsync(ownerId);
            return Ok(campaigns);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "CampaignOwner")]
        public async Task<IActionResult> Create([FromForm] CreateCampaignDto dto)
        {
            string ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (ownerId == null)
                return Unauthorized();

            try
            {
                var campaign = await _campaignService.CreateAsync(dto, ownerId);
                return CreatedAtAction(nameof(GetById), new { id = campaign.Id }, campaign);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpPut("{id}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "CampaignOwner")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateCampaignDto dto)
        {
            string ownerId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (ownerId == null)
                return Unauthorized();

            try
            {
                var result = await _campaignService.UpdateAsync(id, dto, ownerId);
                if (!result)
                    return NotFound();

                return Ok(new { message = "Campaign updated successfully." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [HttpDelete("{campaignId}")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "CampaignOwner,Admin")]

        public async Task<IActionResult> DeleteCampaign(int campaignId)
        {
            var result = await _adminService.DeleteCampaignAsync(campaignId);
            if (!result.Success) return NotFound(result.Message);
            return Ok(result.Message);
        }
    }
}


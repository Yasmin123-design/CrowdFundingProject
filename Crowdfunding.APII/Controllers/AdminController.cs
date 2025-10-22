using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crowdfunding.APII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Bearer", Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("pending-owners")]
        public async Task<IActionResult> GetPendingOwners()
        {
            var users = await _adminService.GetPendingCampaignOwnersAsync();
            return Ok(users);
        }

        [HttpPut("approve-owner/{userId}")]
        public async Task<IActionResult> ApproveOwner(string userId)
        {
            var result = await _adminService.ApproveCampaignOwnerAsync(userId);
            if (!result.Success) return BadRequest(result.Message);
            return Ok(result.Message);
        }
        [HttpDelete("reject-owner/{userId}")]
        public async Task<IActionResult> RejectOwner(string userId)
        {
            var result = await _adminService.RejectCampaignOwnerAsync(userId);
            if (!result.Success) return NotFound(result.Message);
            return Ok(result.Message);
        }

        [HttpGet("campaigns")]
        public async Task<IActionResult> GetAllCampaigns()
        {
            var campaigns = await _adminService.GetAllCampaignsAsync();
            return Ok(campaigns);
        }

        [HttpDelete("campaigns/{campaignId}")]
        public async Task<IActionResult> DeleteCampaign(int campaignId)
        {
            var result = await _adminService.DeleteCampaignAsync(campaignId);
            if (!result.Success) return NotFound(result.Message);
            return Ok(result.Message);
        }
    }
}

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
        private readonly ITransactionService _transactionService;

        public AdminController(IAdminService adminService , ITransactionService transactionService)
        {
            _adminService = adminService;
            _transactionService = transactionService;
        }
        [HttpGet("alltransactions")]
        public async Task<IActionResult> GetAllTransactionsForAdmin()
        {
            var transactions = await _transactionService.GetAllTracsactionsForAdminAsync();
            return Ok(transactions);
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

        [HttpGet("penddingcampaigns")]
        public async Task<IActionResult> GetAllPenddingCampaigns()
        {
            var campaigns = await _adminService.GetAllPenddingCampaignsAsync();
            return Ok(campaigns);
        }
        [HttpGet("users")]
        public async Task<IActionResult> GetAllUsers() =>
            Ok(await _adminService.GetAllUsersAsync());

        [HttpPost("users/{id}/approve")]
        public async Task<IActionResult> ApproveUser(string id)
        {
            var result = await _adminService.ApproveUserAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _adminService.DeleteUserAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }


        [HttpPost("campaigns/{id}/accept")]
        public async Task<IActionResult> AcceptCampaign(int id)
        {
            var result = await _adminService.AcceptCampaignAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("campaigns/{id}/reject")]
        public async Task<IActionResult> RejectCampaign(int id)
        {
            var result = await _adminService.RejectCampaignAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetDashboardStats() =>
            Ok(await _adminService.GetDashboardStatsAsync());
    }

}


using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Crowdfunding.APII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PledgeController : ControllerBase
    {
        private readonly IPledgeService _pledgeService;

        public PledgeController(IPledgeService pledgeService)
        {
            _pledgeService = pledgeService;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Backer")]

        public async Task<IActionResult> Create([FromBody] CreatePledgeDto dto)
        {
            var backerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _pledgeService.CreateAsync(dto, backerId);

            if (!result.Success)
                return Ok(new { message = result.Message }); 

            return Ok(new { message = result.Message, data = result.Data });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pledge = await _pledgeService.GetByIdAsync(id);
            if (pledge == null) return NotFound();
            return Ok(pledge);
        }

        [HttpGet("campaign/{campaignId}")]
        public async Task<IActionResult> GetByCampaign(int campaignId)
        {
            var pledges = await _pledgeService.GetByCampaignAsync(campaignId);
            return Ok(pledges);
        }

        [HttpGet("pledgeswithcampaign")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Backer")]
        public async Task<IActionResult> GetPlegesWithCampaignByBackerId()
        {
            var backerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var pledgeswithcampaigns = await _pledgeService.GetByBackerIdAsync(backerId);
            return Ok(pledgeswithcampaigns);
        }
        [HttpGet("infofordashboardforbacker")]
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Backer")]
        public async Task<IActionResult> DashboardBacker()
        {
            var backerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var infofordashboardbacker = await _pledgeService.GetBackerStatsByBackerIdAsync(backerId);
            return Ok(infofordashboardbacker);
        }
        [HttpPost("{id}/pay")]
        [Authorize(AuthenticationSchemes = "Bearer", Roles = "Backer")]
        public async Task<IActionResult> Pay(int id)
        {
            var clientSecret = await _pledgeService.InitiateStripePaymentAsync(id);
            return Ok(new { clientSecret });
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromQuery] string paymentIntentId)
        {
            var success = await _pledgeService.ConfirmPaymentAsync(paymentIntentId);
            if (!success) return NotFound();
            return Ok(new { message = "Payment confirmed successfully." });
        }
    }
}

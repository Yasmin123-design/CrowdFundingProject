using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Crowdfunding.APII.Controllers
{
    [Route("api/[controller]")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "CampaignOwner")]
    [ApiController]
    public class OwnerController : ControllerBase
    {
        private readonly IOwnerService _ownerService;
        public OwnerController(IOwnerService ownerService)
        {
            _ownerService = ownerService;
        }

        [HttpGet("stats")]
        public async Task<ActionResult<OwnerStatsDto>> GetOwnerStats()
        {
            string ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await _ownerService.GetOwnerStatsAsync(ownerId);
            return Ok(result);
        }
    }
}

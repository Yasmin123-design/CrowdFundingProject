

using Microsoft.AspNetCore.Http;

namespace Crowdfunding.Application.DTOs.PledgeDtos
{
    public class CreatePledgeDto
    {
        public decimal Amount { get; set; }
        public int CampaignId { get; set; }

    }
}

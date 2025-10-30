

using Microsoft.AspNetCore.Http;

namespace Crowdfunding.Application.DTOs.CampaignDtos
{
    public class CreateCampaignDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal GoalAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IFormFile Image { get; set; } 

    }
}

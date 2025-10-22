

namespace Crowdfunding.Application.DTOs.CampaignDtos
{
    public class UpdateCampaignDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal GoalAmount { get; set; }
        public DateTime EndDate { get; set; }
    }
}

using Crowdfunding.Domain.Enums;

namespace Crowdfunding.Application.DTOs.CampaignDtos
{
    public class CampaignDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal GoalAmount { get; set; }
        public decimal CurrentAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public CampaignStatus Status { get; set; }
        public string? OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public string Image { get; set; }
    }
}

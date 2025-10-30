using Crowdfunding.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Crowdfunding_Platform.Models
{
    public class Campaign
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        public string Image { get; set; }
        [Required, MaxLength(2000)]
        public string Description { get; set; }

        [Required]
        public decimal GoalAmount { get; set; }

        public decimal CurrentAmount { get; set; } = 0;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public CampaignStatus Status { get; set; } = CampaignStatus.pendding;
        public string? OwnerId { get; set; }
        public ApplicationUser? Owner { get; set; }

        public ICollection<Pledge>? Pledges { get; set; } = new List<Pledge>();
    }
}

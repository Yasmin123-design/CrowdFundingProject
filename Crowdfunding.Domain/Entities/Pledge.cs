using System.ComponentModel.DataAnnotations;

namespace Crowdfunding_Platform.Models
{
    public class Pledge
    {
        public int Id { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime PledgeDate { get; set; } = DateTime.UtcNow;
        public bool IsPaid { get; set; } = false;
        public string? PaymentIntentId { get; set; }

        public int? CampaignId { get; set; }
        public Campaign? Campaign { get; set; }

        public string BackerId { get; set; }
        public ApplicationUser? Backer { get; set; }
    }
}

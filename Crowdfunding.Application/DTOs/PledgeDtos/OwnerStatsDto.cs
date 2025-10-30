

namespace Crowdfunding.Application.DTOs.PledgeDtos
{
    public class OwnerStatsDto
    {
        public int TotalCampaigns { get; set; }
        public decimal TotalRaised { get; set; }
        public int SuccessfulCampaigns { get; set; }
        public int TotalBackers { get; set; }
        public DateTime? LastDonationDate { get; set; }

    }
}

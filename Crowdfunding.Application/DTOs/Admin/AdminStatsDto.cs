

namespace Crowdfunding.Application.DTOs.Admin
{
    public class AdminStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalCampaigns { get; set; }
        public int ApprovedCampaigns { get; set; }
        public int PendingCampaigns { get; set; }
        public int RejectedCampaigns { get; set; }
        public decimal TotalDonations { get; set; }
    }
}

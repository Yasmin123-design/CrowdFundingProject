using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crowdfunding.Application.DTOs.PledgeDtos
{
    public class BackerStatsDto
    {
        public decimal TotalDonations { get; set; }
        public int SupportedCampaigns { get; set; }
        public decimal LargestDonation { get; set; }
        public DateTime? LastDonationDate { get; set; }
    }
}

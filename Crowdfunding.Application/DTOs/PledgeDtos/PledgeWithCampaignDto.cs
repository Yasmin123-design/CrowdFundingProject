using Crowdfunding.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Crowdfunding.Application.DTOs.PledgeDtos
{
    public class PledgeWithCampaignDto
    {
        public decimal Amount { get; set; }
        public DateTime PledgeDate { get; set; }
        public CampaignStatus Status { get; set; }
        public string CampaignName { get; set; }


    }
}

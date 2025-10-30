

using Microsoft.AspNetCore.Http;

namespace Crowdfunding.Application.DTOs.PledgeDtos
{
    public class PledgeDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PledgeDate { get; set; }
        public int? CampaignId { get; set; }
        public string BackerId { get; set; }
        public string? BackerName { get; set; }  
        public string? BackerEmail { get; set; }

    }
}

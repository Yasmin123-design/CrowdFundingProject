using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.Interfaces.Services;

namespace Crowdfunding.Application.Services
{
    public class OwnerService : IOwnerService
    {
        private readonly ICampaignRepository _campaignRepo;
        private readonly IPledgeRepository _pledgeRepo;

        public OwnerService(ICampaignRepository campaignRepository, IPledgeRepository pledgeRepository)
        {
            _campaignRepo = campaignRepository;
            _pledgeRepo = pledgeRepository;
        }

        public async Task<OwnerStatsDto> GetOwnerStatsAsync(string ownerId)
        {
            var campaigns = await _campaignRepo.GetActiceCampaignForOwnerByOwnerIdAsync(ownerId);

            var campaignIds = campaigns.Select(c => c.Id).ToList();
            var pledges = await _pledgeRepo.GetPledgesByCampaignsAsync(campaignIds);

            return new OwnerStatsDto
            {
                TotalCampaigns = campaigns.Count(),
                TotalRaised = campaigns.Sum(c => c.CurrentAmount),
                SuccessfulCampaigns = campaigns.Count(c => c.Status == 0),
                TotalBackers = pledges.Select(p => p.BackerId).Distinct().Count(),
                LastDonationDate = pledges.Any() ? pledges.Max(p => p.PledgeDate) : (DateTime?)null
            };
        }
    }
}




using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding_Platform.Models;
using Microsoft.EntityFrameworkCore;

namespace Crowdfunding.Infrastructure.Repositories
{
    public class CampaignRepository : GenericRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(CrowdfundingContext context) : base(context) { }

        public async Task<IEnumerable<Campaign>> GetActiveCampaignsAsync()
        {
            return await _context.Campaigns
                .Where(c => c.Status == Domain.Enums.CampaignStatus.Active)
                .ToListAsync();
        }

        public async Task<IEnumerable<Campaign>> GetByOwnerIdAsync(string ownerId)
        {
            return await _context.Campaigns
                .Where(c => c.OwnerId == ownerId)
                .ToListAsync();
        }
    }
}

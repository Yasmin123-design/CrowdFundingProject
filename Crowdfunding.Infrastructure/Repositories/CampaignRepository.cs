

using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Domain.Enums;
using Crowdfunding_Platform.Models;
using Microsoft.EntityFrameworkCore;

namespace Crowdfunding.Infrastructure.Repositories
{
    public class CampaignRepository : GenericRepository<Campaign>, ICampaignRepository
    {
        public CampaignRepository(CrowdfundingContext context) : base(context) { }
        public async Task<IEnumerable<Campaign>> GetCampaignsWithOwnerForAdminAsync()
        {
            return await _context.Campaigns
                .Include(c => c.Owner)
               .ToListAsync();
        }
        public async Task<Campaign> GetCampaignsWithOwnerForAdminByIdAsync(int id)
        {
            return await _context.Campaigns
                .Include(c => c.Owner)
               .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Campaign>> GetPenddingCampaignsWithOwnerForAdminAsync()
        {
            return await _context.Campaigns
                .Include(c => c.Owner)
                .Where(c => c.Status == CampaignStatus.pendding)
                .ToListAsync();
        }
        public async Task<IEnumerable<Campaign>> GetActiceCampaignForOwnerByOwnerIdAsync(string ownerId)
        {
            return await _context.Campaigns
                .Include(c => c.Owner)
                .Where(c => c.OwnerId == ownerId && c.Status == CampaignStatus.Active)
                .ToListAsync();
        }

        public async Task<IEnumerable<Campaign>> GetActiveCampaignsWithOwnerForBackerAsync()
        {
            return await _context.Campaigns
                .Where(c => c.Status == CampaignStatus.Active)
                .ToListAsync();
        }

    }
}

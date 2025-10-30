

using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding_Platform.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace Crowdfunding.Infrastructure.Repositories
{
    public class PledgeRepository : GenericRepository<Pledge>, IPledgeRepository
    {
        public PledgeRepository(CrowdfundingContext context) : base(context) { }

        public async Task<Pledge> FirstOrDefaultAsync(Expression<Func<Pledge, bool>> predicate)
        {
            return await _context.Pledges.FirstOrDefaultAsync(predicate);
        }

        public async Task<IEnumerable<Pledge>> GetByCampaignIdAsync(int campaignId)
        {
            return await _context.Pledges
                .Include(p => p.Backer)
                .Where(p => p.CampaignId == campaignId)
                .ToListAsync();
        }
        public async Task<IEnumerable<Pledge>> GetByBackerIdAsync(string backerId)
        {
            return await _context.Pledges
                .Where(p => p.BackerId == backerId && p.IsPaid)
                .Include(p => p.Campaign)
                .ToListAsync();
        }
        public async Task<List<Pledge>> GetPledgesByCampaignsAsync(List<int> campaignIds)
        {
            return await _context.Pledges
                .Where(p => campaignIds.Contains(p.CampaignId.Value))
                .ToListAsync();
        }
        public async Task<List<Pledge>> GetAllPaidPledgesAsync()
        {
            return await _context.Pledges
                .Where(p => p.IsPaid)
                .ToListAsync();
        }
    }
}

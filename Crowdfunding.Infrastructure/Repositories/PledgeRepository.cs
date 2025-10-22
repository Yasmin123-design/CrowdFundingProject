

using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding_Platform.Models;
using Microsoft.EntityFrameworkCore;
using System;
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
    }
}

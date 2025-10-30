

using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding_Platform.Models;
using Microsoft.EntityFrameworkCore;

namespace Crowdfunding.Infrastructure.Repositories
{
    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(CrowdfundingContext context) : base(context) { }

        public async Task<IEnumerable<Transaction>> GetAllTransactionsForAdmin()
        {
            return await _context.Transactions
                .Include(x => x.Pledge)
                .ThenInclude(x => x.Backer)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transaction>> GetByPledgeIdAsync(int pledgeId)
        {
            return await _context.Transactions
                .Where(t => t.PledgeId == pledgeId)
                .ToListAsync();
        }

    }
}

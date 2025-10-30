
using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Interfaces.Repositories
{
    public interface ITransactionRepository : IBaseRepository<Transaction>
    {
        Task<IEnumerable<Transaction>> GetByPledgeIdAsync(int pledgeId);
        Task<IEnumerable<Transaction>> GetAllTransactionsForAdmin();
    }
}

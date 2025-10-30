

using Crowdfunding.Application.DTOs.TransactionDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionDto>> GetAllTracsactionsForAdminAsync();
        Task<IEnumerable<TransactionDto>> GetByPledgeAsync(int pledgeId);
        Task<TransactionDto?> GetByIdAsync(int id);
    }
}

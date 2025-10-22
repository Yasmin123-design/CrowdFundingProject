

using Crowdfunding.Application.DTOs.TransactionDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface ITransactionService
    {
        Task<TransactionDto> CreateAsync(CreateTransactionDto dto);
        Task<IEnumerable<TransactionDto>> GetByPledgeAsync(int pledgeId);
        Task<TransactionDto?> GetByIdAsync(int id);
        Task<TransactionDto?> UpdateAsync(int id, CreateTransactionDto dto);
        Task<bool> DeleteAsync(int id);
    }
}

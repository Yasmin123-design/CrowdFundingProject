using AutoMapper;
using Crowdfunding.Application.DTOs.TransactionDtos;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.Interfaces.Services;
using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repo;
        private readonly IPledgeRepository _pledgeRepo;
        private readonly IMapper _mapper;

        public TransactionService(
            ITransactionRepository repo,
            IPledgeRepository pledgeRepo,
            IMapper mapper)
        {
            _repo = repo;
            _pledgeRepo = pledgeRepo;
            _mapper = mapper;
        }
        public async Task<TransactionDto?> GetByIdAsync(int id)
        {
            var transaction = await _repo.GetByIdAsync(id);
            if (transaction == null) return null;
            return _mapper.Map<TransactionDto>(transaction);
        }

        public async Task<IEnumerable<TransactionDto>> GetByPledgeAsync(int pledgeId)
        {
            var transactions = await _repo.GetByPledgeIdAsync(pledgeId);
            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }

        public async Task<IEnumerable<TransactionDto>> GetAllTracsactionsForAdminAsync()
        {
            var transactions = await _repo.GetAllTransactionsForAdmin();
            return _mapper.Map<IEnumerable<TransactionDto>>(transactions);
        }
    }
}

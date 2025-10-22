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

        public async Task<TransactionDto?> UpdateAsync(int id, CreateTransactionDto dto)
        {
            var transaction = await _repo.GetByIdAsync(id);
            if (transaction == null) return null;

            transaction.Amount = dto.Amount;
            transaction.PaymentMethod = dto.PaymentMethod;
            transaction.PledgeId = dto.PledgeId;

            await _repo.UpdateAsync(transaction);
            return _mapper.Map<TransactionDto>(transaction);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var transaction = await _repo.GetByIdAsync(id);
            if (transaction == null) return false;

            await _repo.DeleteAsync(transaction);
            return true;
        }
        public async Task<TransactionDto> CreateAsync(CreateTransactionDto dto)
        {
            var pledge = await _pledgeRepo.GetByIdAsync(dto.PledgeId.Value);
            if (pledge == null)
                throw new Exception("Pledge not found.");

            var entity = _mapper.Map<Transaction>(dto);

            await _repo.AddAsync(entity);

            return _mapper.Map<TransactionDto>(entity);
        }
    }
}



using AutoMapper;
using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.Interfaces.Services;
using Crowdfunding_Platform.Models;
using Microsoft.Extensions.Configuration;
using Stripe;

namespace Crowdfunding.Application.Services
{
    public class PledgeService : IPledgeService
    {
        private readonly IPledgeRepository _repo;
        private readonly ICampaignRepository _campaignRepo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly ITransactionRepository _transactionRepo;

        public PledgeService(IPledgeRepository repo, 
            ICampaignRepository campaignRepo,
            IMapper mapper,
            IConfiguration configuration,
            ITransactionRepository transactionRepository
            )
        {
            _repo = repo;
            _campaignRepo = campaignRepo;
            _mapper = mapper;
            _config = configuration;
            _transactionRepo = transactionRepository;
        }
        public async Task<PledgeDto?> GetByIdAsync(int id)
        {
            var pledge = await _repo.GetByIdAsync(id);
            if (pledge == null) return null;
            return _mapper.Map<PledgeDto>(pledge);
        }


        public async Task<PledgeDto?> UpdateAsync(int id, CreatePledgeDto dto)
        {
            var pledge = await _repo.GetByIdAsync(id);
            if (pledge == null) return null;

            pledge.Amount = dto.Amount;
            pledge.CampaignId = dto.CampaignId;

            await _repo.UpdateAsync(pledge);
            return _mapper.Map<PledgeDto>(pledge);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var pledge = await _repo.GetByIdAsync(id);
            if (pledge == null) return false;

            await _repo.DeleteAsync(pledge);
            return true;
        }
        public async Task<(bool Success, string Message, PledgeDto? Data)> CreateAsync(CreatePledgeDto dto, string backerId)
        {
            var entity = _mapper.Map<Pledge>(dto);
            entity.BackerId = backerId;

            var campaign = await _campaignRepo.GetByIdAsync(dto.CampaignId);
            if (campaign == null)
                return (false, "Campaign not found.", null);

            if (campaign.CurrentAmount + dto.Amount > campaign.GoalAmount)
                return (false, "The pledge amount exceeds the campaign goal.", null);

            await _repo.AddAsync(entity);

            var pledgeDto = _mapper.Map<PledgeDto>(entity);

            return (true, "Pledge created successfully.", pledgeDto);
        }


        public async Task<IEnumerable<PledgeDto>> GetByCampaignAsync(int campaignId)
        {
            var pledges = await _repo.GetByCampaignIdAsync(campaignId);
            return _mapper.Map<IEnumerable<PledgeDto>>(pledges);
        }
        public async Task<string> InitiateStripePaymentAsync(int pledgeId)
        {
            var pledge = await _repo.GetByIdAsync(pledgeId);
            if (pledge == null) throw new Exception("Pledge not found.");

            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];

            var options = new PaymentIntentCreateOptions
            {
                Amount = (long)(pledge.Amount * 100), 
                Currency = "usd",
                Metadata = new Dictionary<string, string>
                {
                    { "PledgeId", pledge.Id.ToString() }
                }
            };

            var service = new PaymentIntentService();
            var paymentIntent = await service.CreateAsync(options);

            pledge.PaymentIntentId = paymentIntent.Id;
            await _repo.UpdateAsync(pledge);

            return paymentIntent.ClientSecret;
        }

        public async Task<bool> ConfirmPaymentAsync(string paymentIntentId)
        {
            var pledge = await _repo.FirstOrDefaultAsync(p => p.PaymentIntentId == paymentIntentId);
            if (pledge == null) return false;

            if (!pledge.IsPaid)
            {
                pledge.IsPaid = true;
                await _repo.UpdateAsync(pledge);

                var campaign = await _campaignRepo.GetByIdAsync(pledge.CampaignId.Value);
                if (campaign != null)
                {
                    campaign.CurrentAmount += pledge.Amount;
                    await _campaignRepo.UpdateAsync(campaign);
                }

                var transaction = new Transaction
                {
                    Amount = pledge.Amount,
                    PaymentMethod = "Stripe",
                    PledgeId = pledge.Id
                };
                await _transactionRepo.AddAsync(transaction);
            }

            return true;
        }

    }

}



using AutoMapper;
using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.Interfaces.Services;
using Crowdfunding_Platform.Models;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using System.Threading;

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
            if (campaign.CurrentAmount + dto.Amount == campaign.GoalAmount)
            {
                campaign.Status = Domain.Enums.CampaignStatus.Completed;
                _campaignRepo.UpdateAsync(campaign);
            }

            await _repo.AddAsync(entity);

            var pledgeDto = _mapper.Map<PledgeDto>(entity);
            return (true, "Pledge created successfully.", pledgeDto);
        }

        public async Task<IEnumerable<PledgeDto>> GetByCampaignAsync(int campaignId)
        {
            var pledges = await _repo.GetByCampaignIdAsync(campaignId);
            return _mapper.Map<IEnumerable<PledgeDto>>(pledges);
        }
        public async Task<IEnumerable<PledgeWithCampaignDto>> GetByBackerIdAsync(string backerId)
        {
            var pledges = await _repo.GetByBackerIdAsync(backerId);
            return _mapper.Map<IEnumerable<PledgeWithCampaignDto>>(pledges);
        }

        public async Task<BackerStatsDto> GetBackerStatsByBackerIdAsync(string backerId)
        {
            var pledges = await _repo.GetByBackerIdAsync(backerId);
            return new BackerStatsDto
            {
                TotalDonations = pledges.Sum(p => p.Amount),
                SupportedCampaigns =  pledges.Select(p => p.CampaignId).Distinct().Count(),
                LargestDonation =  pledges.Max(p => p.Amount),
                LastDonationDate =  pledges.Max(p => p.PledgeDate)
            };
        }
        public async Task<object> InitiateStripePaymentAsync(int pledgeId)
        {
            var pledge = await _repo.GetByIdAsync(pledgeId);
            if (pledge == null) throw new Exception("Pledge not found.");

            StripeConfiguration.ApiKey = _config["Stripe:SecretKey"];

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
        {
            new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    Currency = "usd",
                    UnitAmount = (long)(pledge.Amount * 100),
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = "Donation for Campaign"
                    }
                },
                Quantity = 1
            }
        },
                Mode = "payment",
                SuccessUrl = "http://localhost:4200/success?session_id={CHECKOUT_SESSION_ID}",
                CancelUrl = "http://localhost:4200/cancel",
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            pledge.PaymentIntentId = session.Id;
            await _repo.UpdateAsync(pledge);

            return new
            {
                url = session.Url,
                sessionId = session.Id
            };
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

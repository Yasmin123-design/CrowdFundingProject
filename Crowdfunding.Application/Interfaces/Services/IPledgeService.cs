

using Crowdfunding.Application.DTOs.PledgeDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface IPledgeService
    {
        Task<(bool Success, string Message, PledgeDto? Data)> CreateAsync(CreatePledgeDto dto, string backerId);
        Task<IEnumerable<PledgeDto>> GetByCampaignAsync(int campaignId);
        Task<IEnumerable<PledgeWithCampaignDto>> GetByBackerIdAsync(string backerId);
        Task<BackerStatsDto> GetBackerStatsByBackerIdAsync(string backerId);
        Task<PledgeDto?> GetByIdAsync(int id);
        Task<PledgeDto?> UpdateAsync(int id, CreatePledgeDto dto);
        Task<bool> DeleteAsync(int id);
        Task<object> InitiateStripePaymentAsync(int pledgeId);
        Task<bool> ConfirmPaymentAsync(string paymentIntentId);
    }
}

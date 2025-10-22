

using Crowdfunding.Application.DTOs;
using Crowdfunding.Application.DTOs.CampaignDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
        public interface IAdminService
        {
            Task<IEnumerable<UserSummaryDto>> GetPendingCampaignOwnersAsync();
            Task<(bool Success, string Message)> ApproveCampaignOwnerAsync(string userId);
            Task<(bool Success, string Message)> RejectCampaignOwnerAsync(string userId);

            Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync();
            Task<(bool Success, string Message)> DeleteCampaignAsync(int campaignId);
        }
    
}

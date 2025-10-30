

using Crowdfunding.Application.DTOs;
using Crowdfunding.Application.DTOs.Admin;
using Crowdfunding.Application.DTOs.CampaignDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
        public interface IAdminService
        {
        Task<IEnumerable<CampaignDto>> GetAllPenddingCampaignsAsync();
        Task<IEnumerable<UserSummaryDto>> GetPendingCampaignOwnersAsync();
        Task<(bool Success, string Message)> ApproveCampaignOwnerAsync(string userId);
        Task<(bool Success, string Message)> RejectCampaignOwnerAsync(string userId);
        Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync();
        Task<(bool Success, string Message)> DeleteCampaignAsync(int campaignId);
        Task<IEnumerable<UserSummaryDto>> GetAllUsersAsync();
        Task<(bool Success, string Message)> ApproveUserAsync(string userId);
        Task<(bool Success, string Message)> DeleteUserAsync(string userId);
        Task<(bool Success, string Message)> AcceptCampaignAsync(int campaignId);
        Task<(bool Success, string Message)> RejectCampaignAsync(int campaignId);
        Task<AdminStatsDto> GetDashboardStatsAsync();
        }
    
}

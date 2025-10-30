

using Crowdfunding.Domain.Enums;
using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Interfaces.Repositories
{
    public interface ICampaignRepository : IBaseRepository<Campaign>
    {
        Task<IEnumerable<Campaign>> GetActiveCampaignsWithOwnerForBackerAsync();
        Task<IEnumerable<Campaign>> GetCampaignsWithOwnerForAdminAsync();
        Task<Campaign> GetCampaignsWithOwnerForAdminByIdAsync(int id);
        Task<IEnumerable<Campaign>> GetActiceCampaignForOwnerByOwnerIdAsync(string ownerId);
        Task<IEnumerable<Campaign>> GetPenddingCampaignsWithOwnerForAdminAsync();
    }
}

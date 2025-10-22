

using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Interfaces.Repositories
{
    public interface ICampaignRepository : IBaseRepository<Campaign>
    {
        Task<IEnumerable<Campaign>> GetActiveCampaignsAsync();
        Task<IEnumerable<Campaign>> GetByOwnerIdAsync(string ownerId);
    }
}

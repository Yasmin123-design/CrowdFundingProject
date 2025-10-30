

using Crowdfunding_Platform.Models;
using System.Linq.Expressions;

namespace Crowdfunding.Application.Interfaces.Repositories
{
    public interface IPledgeRepository : IBaseRepository<Pledge>
    {
        Task<List<Pledge>> GetAllPaidPledgesAsync();
        Task<Pledge> FirstOrDefaultAsync(Expression<Func<Pledge, bool>> predicate);
        Task<IEnumerable<Pledge>> GetByCampaignIdAsync(int campaignId);
        Task<IEnumerable<Pledge>> GetByBackerIdAsync(string backerId);
        Task<List<Pledge>> GetPledgesByCampaignsAsync(List<int> campaignIds);

    }
}

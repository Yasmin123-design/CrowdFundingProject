

using Crowdfunding_Platform.Models;
using System.Linq.Expressions;

namespace Crowdfunding.Application.Interfaces.Repositories
{
    public interface IPledgeRepository : IBaseRepository<Pledge>
    {
        Task<Pledge> FirstOrDefaultAsync(Expression<Func<Pledge, bool>> predicate);
        Task<IEnumerable<Pledge>> GetByCampaignIdAsync(int campaignId);
    }
}

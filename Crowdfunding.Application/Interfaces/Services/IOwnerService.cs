using Crowdfunding.Application.DTOs.PledgeDtos;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface IOwnerService
    {
        Task<OwnerStatsDto> GetOwnerStatsAsync(string ownerId);
    }
}

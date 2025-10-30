using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Domain.Enums;
using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Interfaces.Services
{
    public interface ICampaignService
    {
        Task<IEnumerable<CampaignDto>> GetAllActiveCampaignsForBackerAsync();

        Task<CampaignDto?> GetByIdAsync(int id);

        Task<CampaignDto> CreateAsync(CreateCampaignDto dto, string ownerId);

        Task<bool> UpdateAsync(int id, UpdateCampaignDto dto, string ownerId);

        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<CampaignDto>> GetByOwnerIdAsync(string ownerId);
    }
}

using AutoMapper;
using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.Interfaces.Services;
using Crowdfunding.Domain.Enums;
using Crowdfunding_Platform.Models;
using Microsoft.AspNetCore.Identity;

namespace Crowdfunding_Platform.Services
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _repo;
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;


        public CampaignService(ICampaignRepository repo,
            IMapper mapper,
            UserManager<ApplicationUser> userManager)

        {
            _repo = repo;
            _mapper = mapper;
            _userManager = userManager;
        }

        public async Task<IEnumerable<CampaignDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<CampaignDto>>(items);
        }

        public async Task<CampaignDto?> GetByIdAsync(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<CampaignDto>(item);
        }

        public async Task<CampaignDto> CreateAsync(CreateCampaignDto dto, string ownerId)
        {
            var user = await _userManager.FindByIdAsync(ownerId);
            if (user == null)
                throw new Exception("User not found.");

            if (!user.IsApproved)
                throw new UnauthorizedAccessException("Your account is pending admin approval. You cannot create campaigns yet.");

            var campaign = _mapper.Map<Campaign>(dto);
            campaign.OwnerId = ownerId;
            campaign.Status = CampaignStatus.Active;
            campaign.StartDate = DateTime.UtcNow;

            await _repo.AddAsync(campaign);

            return _mapper.Map<CampaignDto>(campaign);
        }


        public async Task<bool> UpdateAsync(int id, UpdateCampaignDto dto, string ownerId)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            if (existing.OwnerId != ownerId)
                throw new UnauthorizedAccessException("You are not allowed to edit this campaign.");

            _mapper.Map(dto, existing);
            await _repo.UpdateAsync(existing);
            return true;
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }
        public async Task<IEnumerable<CampaignDto>> GetActiveCampaignsAsync()
        {
            var campaigns = await _repo.GetActiveCampaignsAsync();
            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);
        }

        public async Task<IEnumerable<CampaignDto>> GetByOwnerIdAsync(string ownerId)
        {
            var campaigns = await _repo.GetByOwnerIdAsync(ownerId);
            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);
        }
    }
}

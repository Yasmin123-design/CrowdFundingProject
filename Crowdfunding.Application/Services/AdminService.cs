

using AutoMapper;
using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Application.DTOs;
using Crowdfunding_Platform.Models;
using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Crowdfunding.Application.Interfaces.Repositories;

namespace Crowdfunding.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ICampaignRepository _campaignRepo;
        private readonly IEmailSender _emailSender;

        public AdminService(
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            ICampaignRepository campaignRepository,
            IEmailSender emailSender
            )
        {
            _userManager = userManager;
            _mapper = mapper;
            _campaignRepo = campaignRepository;
            _emailSender = emailSender;
        }


        public async Task<IEnumerable<UserSummaryDto>> GetPendingCampaignOwnersAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("CampaignOwner");
            var pending = _mapper.Map<IEnumerable<UserSummaryDto>>(users.Where(u => !u.IsApproved));
            return pending;
        }

        public async Task<(bool Success, string Message)> ApproveCampaignOwnerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found.");

            if (user.IsApproved)
                return (false, "User already approved.");

            user.IsApproved = true;
            await _userManager.UpdateAsync(user);

            await _emailSender.SendEmailAsync(user.Email, "Approval Email",
                "Your Campaign Has Been Accepted");

            return (true, "Campaign owner approved successfully.");
        }

        public async Task<(bool Success, string Message)> RejectCampaignOwnerAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found.");

            await _userManager.DeleteAsync(user);

            await _emailSender.SendEmailAsync(user.Email, "Rejected Email",
                "Your Campaign Has Been Rejected");
            return (true, "Campaign owner rejected and deleted.");
        }

        public async Task<IEnumerable<CampaignDto>> GetAllCampaignsAsync()
        {
            var campaigns = await _campaignRepo.GetAllAsync();

            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);

        }

        public async Task<(bool Success, string Message)> DeleteCampaignAsync(int campaignId)
        {
            var campaign = await _campaignRepo.GetByIdAsync(campaignId);
            if (campaign == null)
                return (false, "Campaign not found.");

            _campaignRepo.DeleteAsync(campaign);
            return (true, "Campaign deleted successfully.");
        }
    }
}

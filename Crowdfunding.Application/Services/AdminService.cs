

using AutoMapper;
using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Application.DTOs;
using Crowdfunding_Platform.Models;
using Crowdfunding.Application.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Crowdfunding.Application.Interfaces.Repositories;
using Crowdfunding.Application.DTOs.Admin;
using Crowdfunding.Domain.Enums;

namespace Crowdfunding.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMapper _mapper;
        private readonly ICampaignRepository _campaignRepo;
        private readonly IPledgeRepository _pledgeRepository;
        private readonly IEmailSender _emailSender;

        public AdminService(
            UserManager<ApplicationUser> userManager,
            IMapper mapper,
            ICampaignRepository campaignRepository,
            IEmailSender emailSender,
            IPledgeRepository pledgeRepository
            )
        {
            _userManager = userManager;
            _mapper = mapper;
            _campaignRepo = campaignRepository;
            _emailSender = emailSender;
            _pledgeRepository = pledgeRepository;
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
            var campaigns = await _campaignRepo.GetCampaignsWithOwnerForAdminAsync();

            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);

        }
        public async Task<IEnumerable<CampaignDto>> GetAllPenddingCampaignsAsync()
        {
            var campaigns = await _campaignRepo.GetPenddingCampaignsWithOwnerForAdminAsync();

            return _mapper.Map<IEnumerable<CampaignDto>>(campaigns);

        }
        public async Task<(bool Success, string Message)> DeleteCampaignAsync(int campaignId)
        {
            var campaign = await _campaignRepo.GetByIdAsync(campaignId);
            if (campaign == null)
                return (false, "Campaign not found.");

            await _campaignRepo.DeleteAsync(campaign);
            return (true, "Campaign deleted successfully.");
        }
        public async Task<IEnumerable<UserSummaryDto>> GetAllUsersAsync()
        {
            var users = _userManager.Users.ToList();
            return _mapper.Map<IEnumerable<UserSummaryDto>>(users);
        }

        public async Task<(bool Success, string Message)> ApproveUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found.");

            if (user.IsApproved)
                return (false, "User already approved.");

            user.IsApproved = true;
            await _userManager.UpdateAsync(user);

            await _emailSender.SendEmailAsync(user.Email, "Approval", "Your account has been approved.");
            return (true, "User approved successfully.");
        }

        public async Task<(bool Success, string Message)> DeleteUserAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return (false, "User not found.");

            await _userManager.DeleteAsync(user);
            return (true, "User deleted successfully.");
        }

        public async Task<(bool Success, string Message)> AcceptCampaignAsync(int campaignId)
        {
            var campaign = await _campaignRepo.GetCampaignsWithOwnerForAdminByIdAsync(campaignId);
            if (campaign == null)
                return (false, "Campaign not found.");

            if (campaign.Status == CampaignStatus.Active)
                return (false, "Campaign is already approved.");

            campaign.Status=CampaignStatus.Active;
            await _campaignRepo.UpdateAsync(campaign);

            await _emailSender.SendEmailAsync(campaign.Owner.Email, "Campaign Approved",
                $"Your campaign '{campaign.Title}' has been approved.");

            return (true, "Campaign approved successfully.");
        }

        public async Task<(bool Success, string Message)> RejectCampaignAsync(int campaignId)
        {
            var campaign = await _campaignRepo.GetCampaignsWithOwnerForAdminByIdAsync(campaignId);
            if (campaign == null)
                return (false, "Campaign not found.");

            if (campaign.Status == CampaignStatus.Cancelled)
                return (false, "Campaign is already rejected.");

            campaign.Status = CampaignStatus.Cancelled;
            await _campaignRepo.UpdateAsync(campaign);

            await _emailSender.SendEmailAsync(campaign.Owner.Email, "Campaign Rejected",
                $"Your campaign '{campaign.Title}' has been rejected.");

            return (true, "Campaign rejected successfully.");
        }

        public async Task<AdminStatsDto> GetDashboardStatsAsync()
        {
            var campaigns = await _campaignRepo.GetAllAsync();
            var totalCampaigns = campaigns.Count();
            var rejected = campaigns.Count(c => c.Status == CampaignStatus.Cancelled);
            var approved = campaigns.Count(c => c.Status == CampaignStatus.Active);
            var pending = campaigns.Count(c => c.Status == CampaignStatus.pendding);

            var paidPledges = await _pledgeRepository.GetAllPaidPledgesAsync();
            var totalDonations = paidPledges.Count();
            var totalUsers = _userManager.Users.Count();

            return new AdminStatsDto
            {
                TotalCampaigns = totalCampaigns,
                ApprovedCampaigns = approved,
                RejectedCampaigns = rejected,
                PendingCampaigns = pending,
                TotalDonations = totalDonations,
                TotalUsers = totalUsers
            };
        }
    }
}

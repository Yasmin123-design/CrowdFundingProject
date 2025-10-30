
using AutoMapper;
using Crowdfunding.Application.DTOs;
using Crowdfunding.Application.DTOs.Auth;
using Crowdfunding.Application.DTOs.CampaignDtos;
using Crowdfunding.Application.DTOs.PledgeDtos;
using Crowdfunding.Application.DTOs.TransactionDtos;
using Crowdfunding_Platform.Models;

namespace Crowdfunding.Application.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Campaign, CampaignDto>().ReverseMap();
            CreateMap<CreateCampaignDto, Campaign>();
            CreateMap<UpdateCampaignDto, Campaign>();

            CreateMap<Pledge, PledgeDto>()
    .ForMember(dest => dest.BackerName, opt => opt.MapFrom(src => src.Backer.UserName))
    .ForMember(dest => dest.BackerEmail, opt => opt.MapFrom(src => src.Backer.Email));

            CreateMap<Pledge, PledgeWithCampaignDto>()
.ForMember(dest => dest.CampaignName, opt => opt.MapFrom(src => src.Campaign.Title))
.ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
.ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Campaign.Status))
.ForMember(dest => dest.PledgeDate, opt => opt.MapFrom(src => src.PledgeDate));


            CreateMap<CreatePledgeDto, Pledge>();

            CreateMap<Transaction, TransactionDto>()
.ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
.ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
.ForMember(dest => dest.BackerName, opt => opt.MapFrom(src => src.Pledge.Backer.FullName))
.ForMember(dest => dest.TransactionDate, opt => opt.MapFrom(src => src.TransactionDate))
.ForMember(dest => dest.BackerEmail, opt => opt.MapFrom(src => src.Pledge.Backer.Email));

            CreateMap<CreateTransactionDto, Transaction>();
            CreateMap<RegisterDto, ApplicationUser>()
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.FullName));

            CreateMap<ApplicationUser, UserSummaryDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => "CampaignOwner"));

            CreateMap<Campaign, CampaignDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner != null ? src.Owner.FullName : "Unknown"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
            CreateMap<ApplicationUser, UserProfileDto>();

            CreateMap<UpdateUserProfileDto, ApplicationUser>();
        }
    }
    
}

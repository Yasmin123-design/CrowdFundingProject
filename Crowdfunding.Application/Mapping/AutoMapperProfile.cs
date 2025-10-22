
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

            CreateMap<Pledge, PledgeDto>().ReverseMap();
            CreateMap<CreatePledgeDto, Pledge>();

            CreateMap<Transaction, TransactionDto>().ReverseMap();
            CreateMap<CreateTransactionDto, Transaction>();
            CreateMap<RegisterDto, ApplicationUser>()
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.FullName));

            CreateMap<ApplicationUser, UserSummaryDto>()
            .ForMember(dest => dest.Role, opt => opt.MapFrom(src => "CampaignOwner"));

            CreateMap<Campaign, CampaignDto>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner != null ? src.Owner.FullName : "Unknown"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
    
}

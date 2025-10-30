using Crowdfunding.Application.Interfaces.Services;
using Crowdfunding.Application.Services;
using Crowdfunding_Platform.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Crowdfunding.Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<ICampaignService, CampaignService>();
            services.AddScoped<IPledgeService, PledgeService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IAdminService, AdminService>();
            services.AddScoped<IOwnerService, OwnerService>();

            return services;
        }
    }
}

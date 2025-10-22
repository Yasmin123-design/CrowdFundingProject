using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Crowdfunding_Platform.Models
{
    public class CrowdfundingContext : IdentityDbContext<ApplicationUser>
    {
        public CrowdfundingContext(DbContextOptions<CrowdfundingContext> options) : base(options) { }

        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Pledge> Pledges { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Pledge>()
                .HasOne(p => p.Campaign)
                .WithMany(c => c.Pledges)
                .HasForeignKey(p => p.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Pledge>()
                .HasOne(p => p.Backer)
                .WithMany(u => u.Pledges)
                .HasForeignKey(p => p.BackerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Campaign>()
                .HasOne(c => c.Owner)
                .WithMany(u => u.Campaigns)
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Transaction>()
                .HasOne(t => t.Pledge)
                .WithMany()
                .HasForeignKey(t => t.PledgeId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Campaign>()
                .Property(c => c.GoalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Campaign>()
                .Property(c => c.CurrentAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Pledge>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
        }

    }
}

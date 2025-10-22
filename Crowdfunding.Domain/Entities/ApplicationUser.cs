
using Microsoft.AspNetCore.Identity;

namespace Crowdfunding_Platform.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public bool IsApproved { get; set; } = false;

        public ICollection<Campaign>? Campaigns { get; set; } = new List<Campaign>();
        public ICollection<Pledge>? Pledges { get; set; } = new List<Pledge>();       

    }
}

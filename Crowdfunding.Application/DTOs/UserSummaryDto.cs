

namespace Crowdfunding.Application.DTOs
{
    public class UserSummaryDto
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public bool IsApproved { get; set; }
    }
}

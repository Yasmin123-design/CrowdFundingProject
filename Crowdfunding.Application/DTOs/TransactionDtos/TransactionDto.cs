

namespace Crowdfunding.Application.DTOs.TransactionDtos
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string PaymentMethod { get; set; }
        public string BackerName { get; set; }
        public string BackerEmail { get; set; }
        public int? PledgeId { get; set; }
    }
}

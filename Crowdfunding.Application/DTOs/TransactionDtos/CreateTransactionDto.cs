

namespace Crowdfunding.Application.DTOs.TransactionDtos
{
    public class CreateTransactionDto
    {
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
        public int? PledgeId { get; set; }
    }
}

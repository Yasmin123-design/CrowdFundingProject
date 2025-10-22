namespace Crowdfunding_Platform.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; } = DateTime.UtcNow;

        public string PaymentMethod { get; set; } 

        public int? PledgeId { get; set; }
        public Pledge? Pledge { get; set; }
    }
}

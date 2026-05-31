
namespace Ecommerce.Core.DTOs.Responses
{
    public class PaymentRespose
    {
        public int Id { get; set; } 
        public int OrderId { get; set; }
        public decimal Amount { get; set; }

        public string Method { get; set; } = null;

        public string Status { get; set; } = null;
        public String? TransactionId { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}

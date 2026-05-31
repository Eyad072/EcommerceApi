
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DTOs.Requests
{
    public class PaymentRequest
    {
        [Required]
        public int OrderId {  get; set; }
        [Required]
        public string PaymentMethodId { get; set; } = null;
    }
}

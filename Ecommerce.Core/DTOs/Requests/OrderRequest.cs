using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Core.DTOs.Requests
{
    public class OrderRequest
    {
        [Required]
        public int AddressId { get; set; }
        public string? Notes { get; set; }
    }
}
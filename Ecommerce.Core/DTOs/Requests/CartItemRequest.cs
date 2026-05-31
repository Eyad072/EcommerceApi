using System.ComponentModel.DataAnnotations;
namespace Ecommerce.Core.DTOs.Requests
{
    public class CartItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}

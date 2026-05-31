using System.ComponentModel.DataAnnotations;


namespace Ecommerce.Core.DTOs.Responses
{
    public class CartItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null;
        public string? ProductImage{ get; set; }

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public decimal TotalPrice { get; set; }
    }

    public class CartResponse
    {
        public int Id { get; set; }
        public List<CartItemResponse> Items { get; set; }
        public decimal TotalAmount { get; set; }

        public int TotalItems { get; set; }
    }
}

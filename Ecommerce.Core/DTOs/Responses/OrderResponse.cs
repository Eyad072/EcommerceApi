namespace Ecommerce.Core.DTOs.Responses
{
    public class OrderItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class OrderResponse
    {
        public int Id { get; set; }
        public string Status { get; set; } = null!;
        public decimal TotalAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Discount { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public int AddressId { get; set; }
        public List<OrderItemResponse> Items { get; set; } = new();
    }
}

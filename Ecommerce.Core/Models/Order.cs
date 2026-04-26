namespace Ecommerce.Core.Models
{
    public class Order : BaseEntity
    {
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public string Status { get; set; } = "Pending";
        public decimal TotalAmount { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Discount { get; set; }
        public string? Notes { get; set; }
        public int AddressId { get; set; }
        public Address Address { get; set; } = null!;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public Payment? Payment { get; set; }
    }
}
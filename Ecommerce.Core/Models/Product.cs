

namespace Ecommerce.Core.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null;
        public string? Description { get; set; }

        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }

        public int Stock {  get; set; }

        public string? Brand { get; set; }
        public bool IsActive { get; set; } = true;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null;

        public ICollection<ProductImage> productImages { get; set; } = new List<ProductImage>();
        public ICollection<CartItem> items { get; set; } = new List<CartItem>();
        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public ICollection<Review> Reviews{ get; set; } = new List<Review>();

    }
}


namespace Ecommerce.Core.Models
{
    public class CartItem : BaseEntity
    {
        public int CartId {  get; set; }
        public Cart Cart { get; set; } = null;
        public int ProductId { get; set; }
        public Product product { get; set; } = null;

        public int Quantity { get; set; }
        public decimal Price { get; set; }

    }
}

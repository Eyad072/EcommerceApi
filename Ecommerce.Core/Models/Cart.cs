

namespace Ecommerce.Core.Models
{
    public class Cart :BaseEntity
    {
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null;

        public ICollection<CartItem> items { get; set; } = new List<CartItem>();
    }
}

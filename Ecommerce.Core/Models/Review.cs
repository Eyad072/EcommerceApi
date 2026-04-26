namespace Ecommerce.Core.Models
{
    public class Review : BaseEntity
    {
        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }
}
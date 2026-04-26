

namespace Ecommerce.Core.Models
{
    public class Category :BaseEntity
    {
        public string Name { get; set; } = null;

        public string? Description { get; set; } 

        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;

        public int ? ParentCategoryId { get; set; }
        public Category ParentCategory { get; set; }

        public ICollection<Category> Subcategories { get; set; }= new List<Category>();

        public ICollection<Product> products{ get; set; } = new List<Product>();



    }
}

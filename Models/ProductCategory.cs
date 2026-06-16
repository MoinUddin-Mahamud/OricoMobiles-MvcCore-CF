using System.ComponentModel.DataAnnotations;

namespace OricoMobiles_MvcCore_CF.Models
{
    public class ProductCategory
    {
        [Key]
        public int ProductCategoryId { get; set; }

        [Required]
        [MaxLength(150)]
        public string? CategoryName { get; set; }

        [MaxLength(500)]
        public string? CategoryDescription { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}

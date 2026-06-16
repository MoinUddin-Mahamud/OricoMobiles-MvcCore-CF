using System.ComponentModel.DataAnnotations;

namespace OricoMobiles_MvcCore_CF.ViewModels
{
    public class ProductCategoryViewModel
    {
        public int ProductCategoryId { get; set; }

        [Required(ErrorMessage = "Category Name is required")]
        [Display(Name = "Category Name")]
        [StringLength(150)]
        public string CategoryName { get; set; } = string.Empty;

        [Display(Name = "Category Description")]
        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string? CategoryDescription { get; set; }
    }
}

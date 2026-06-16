using System.ComponentModel.DataAnnotations;

namespace OricoMobiles_MvcCore_CF.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required]
        [MaxLength(150)]
        public string? CustomerName { get; set; }

        [MaxLength(20)]
        public string? ContactNumber { get; set; }

        [MaxLength(300)]
        public string? ContactAddress { get; set; }

        [MaxLength(150)]
        [EmailAddress]
        public string? Email { get; set; }

        [MaxLength(10)]
        public string? Gender { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}

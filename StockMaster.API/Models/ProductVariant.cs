using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockMaster.API.Models
{
    public class ProductVariant
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string VariantName { get; set; } = string.Empty;

        // Foreign key
        [ForeignKey(nameof(Product))]
        public Guid ProductId { get; set; }

        // Navigation properties
        public virtual Product? Product { get; set; }
        public virtual ICollection<VariantOption> Options { get; set; } = new List<VariantOption>();
    }
}
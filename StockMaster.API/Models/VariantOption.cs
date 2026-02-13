using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockMaster.API.Models
{
    public class VariantOption
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(100)]
        public string OptionValue { get; set; } = string.Empty;

        public int Stock { get; set; } = 0;

        // Foreign key
        [ForeignKey(nameof(ProductVariant))]
        public Guid ProductVariantId { get; set; }

        // Navigation property
        public virtual ProductVariant? ProductVariant { get; set; }
    }
}
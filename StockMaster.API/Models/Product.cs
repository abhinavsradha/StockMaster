using System.ComponentModel.DataAnnotations;

namespace StockMaster.API.Models
{
    public class Product
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;

        public byte[]? ProductImage { get; set; }

        public DateTimeOffset CreatedDate { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset UpdatedDate { get; set; } = DateTimeOffset.Now;

        public Guid CreatedUser { get; set; } = Guid.Empty;

        public bool IsFavourite { get; set; } = false;

        public bool Active { get; set; } = true;

        [StringLength(100)]
        public string HSNCode { get; set; } = string.Empty;

        public decimal TotalStock { get; set; } = 0;

        // Navigation property
        public virtual ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
    }
}
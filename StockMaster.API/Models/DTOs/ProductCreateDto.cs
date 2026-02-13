using System.ComponentModel.DataAnnotations;

namespace StockMaster.API.Models.DTOs
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product name is required")]
        [StringLength(200, ErrorMessage = "Product name cannot exceed 200 characters")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product code is required")]
        [StringLength(50, ErrorMessage = "Product code cannot exceed 50 characters")]
        public string ProductCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "At least one variant is required")]
        [MinLength(1, ErrorMessage = "At least one variant is required")]
        public List<VariantCreateDto> Variants { get; set; } = new();
    }

    public class VariantCreateDto
    {
        [Required(ErrorMessage = "Variant name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "At least one option is required")]
        [MinLength(1, ErrorMessage = "At least one option is required")]
        public List<string> Options { get; set; } = new();
    }
}
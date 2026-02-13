using System.ComponentModel.DataAnnotations;

namespace StockMaster.Blazor.Models
{
    public class ProductCreateDto
    {
        [Required(ErrorMessage = "Product name is required")]
        public string ProductName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Product code is required")]
        public string ProductCode { get; set; } = string.Empty;

        public List<VariantCreateDto> Variants { get; set; } = new();
    }

    public class VariantCreateDto
    {
        [Required(ErrorMessage = "Variant name is required")]
        public string Name { get; set; } = string.Empty;

        public List<string> Options { get; set; } = new();
    }
}
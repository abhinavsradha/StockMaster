namespace StockMaster.API.Models.DTOs
{
    public class ProductViewDto
    {
        public Guid Id { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal TotalStock { get; set; }
        public bool Active { get; set; }
        public List<VariantViewDto> Variants { get; set; } = new();
    }

    public class VariantViewDto
    {
        public Guid Id { get; set; }
        public string VariantName { get; set; } = string.Empty;
        public List<OptionViewDto> Options { get; set; } = new();
    }

    public class OptionViewDto
    {
        public Guid Id { get; set; }
        public string OptionValue { get; set; } = string.Empty;
        public int Stock { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace StockMaster.Blazor.Models
{
    public class AddStockDto
    {
        [Required]
        public Guid OptionId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }
    }

    public class RemoveStockDto
    {
        [Required]
        public Guid OptionId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }
    }
}
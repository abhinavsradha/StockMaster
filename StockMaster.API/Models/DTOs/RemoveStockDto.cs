using System.ComponentModel.DataAnnotations;

namespace StockMaster.API.Models.DTOs
{
    public class RemoveStockDto
    {
        [Required(ErrorMessage = "Option ID is required")]
        public Guid OptionId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace ErpApi.DTOs.StockMovement
{
    public class CreateStockMovementDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ürün seçilmelidir.")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Miktar zorunludur.")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Hareket tipi zorunludur.")]
        public string MovementType { get; set; } = string.Empty;

        [MaxLength(255)]
        public string? Note { get; set; }
    }
}
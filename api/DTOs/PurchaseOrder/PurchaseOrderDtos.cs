using System.ComponentModel.DataAnnotations;

namespace ErpApi.DTOs.PurchaseOrder;

public class PurchaseOrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSku { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class StockThresholdWarningDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal OpenOrderedQuantity { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal ProjectedStock { get; set; }
    public decimal MaxStockLevel { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class PurchaseOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int CreatedBy { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<PurchaseOrderItemDto> Items { get; set; } = new();
    public List<StockThresholdWarningDto> Warnings { get; set; } = new();
}

public class CreatePurchaseOrderItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ürün seçiniz.")]
    public int ProductId { get; set; }

    [Range(0.001, double.MaxValue, ErrorMessage = "Miktar 0'dan büyük olmalıdır.")]
    public decimal Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim fiyat negatif olamaz.")]
    public decimal? UnitPrice { get; set; }
}

public class CreatePurchaseOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir tedarikçi seçiniz.")]
    public int SupplierId { get; set; }

    [MaxLength(30)]
    public string? OrderNo { get; set; }

    [MinLength(1, ErrorMessage = "Siparişte en az bir ürün kalemi olmalıdır.")]
    public List<CreatePurchaseOrderItemDto> Items { get; set; } = new();
}

public class UpdatePurchaseOrderStatusDto
{
    [Required(ErrorMessage = "Yeni sipariş durumu zorunludur.")]
    public string Status { get; set; } = string.Empty;
}
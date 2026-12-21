using System.ComponentModel.DataAnnotations;

namespace ErpApi.DTOs.SalesOrder;

public class SalesOrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class SalesOrderDto
{
    public int Id { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int CreatedBy { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<SalesOrderItemDto> Items { get; set; } = new();
}

public class CreateSalesOrderItemDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ürün seçiniz.")]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Miktar en az 1 olmalıdır.")]
    public int Quantity { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Birim fiyat negatif olamaz.")]
    public decimal? UnitPrice { get; set; }
}

public class CreateSalesOrderDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir müşteri seçiniz.")]
    public int CustomerId { get; set; }

    [MaxLength(30)]
    public string? OrderNo { get; set; }

    [MinLength(1, ErrorMessage = "Siparişte en az bir ürün kalemi olmalıdır.")]
    public List<CreateSalesOrderItemDto> Items { get; set; } = new();
}

public class UpdateSalesOrderStatusDto
{
    [Required(ErrorMessage = "Yeni sipariş durumu zorunludur.")]
    public string Status { get; set; } = string.Empty;
}
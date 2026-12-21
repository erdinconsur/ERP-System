using System.ComponentModel.DataAnnotations;

namespace ErpApi.DTOs.Supplier;

public class SupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateSupplierDto
{
    [Required(ErrorMessage = "Tedarikçi adı zorunludur.")]
    [MaxLength(200, ErrorMessage = "Tedarikçi adı en fazla 200 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Vergi numarası en fazla 20 karakter olabilir.")]
    public string? TaxNumber { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [MaxLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
    public string? Email { get; set; }

    [MaxLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
    public string? Phone { get; set; }

    [MaxLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateSupplierDto
{
    [Required(ErrorMessage = "Tedarikçi adı zorunludur.")]
    [MaxLength(200, ErrorMessage = "Tedarikçi adı en fazla 200 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Vergi numarası en fazla 20 karakter olabilir.")]
    public string? TaxNumber { get; set; }

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [MaxLength(150, ErrorMessage = "E-posta en fazla 150 karakter olabilir.")]
    public string? Email { get; set; }

    [MaxLength(30, ErrorMessage = "Telefon en fazla 30 karakter olabilir.")]
    public string? Phone { get; set; }

    [MaxLength(500, ErrorMessage = "Adres en fazla 500 karakter olabilir.")]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
}

public class SupplierPagedResultDto
{
    public List<SupplierDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
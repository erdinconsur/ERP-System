using System.ComponentModel.DataAnnotations;

namespace ErpApi.DTOs.Category;

public class UpdateCategoryDto
{
    [Required(ErrorMessage = "Kategori adı boş bırakılamaz.")]
    [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;
}
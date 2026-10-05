using System.ComponentModel.DataAnnotations.Schema;

namespace ErpApi.Models;

public partial class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;

    [Column("parent_id")]
    public int? ParentId { get; set; }

    public virtual ICollection<Category> InverseParent { get; set; } = new List<Category>();
    public virtual Category? Parent { get; set; }
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Kategoriler
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public string Tur { get; set; } = null!;

    public int? UstId { get; set; }

    public virtual ICollection<Kategoriler> InverseUst { get; set; } = new List<Kategoriler>();

    public virtual ICollection<Urunler> Urunlers { get; set; } = new List<Urunler>();

    public virtual Kategoriler? Ust { get; set; }
}

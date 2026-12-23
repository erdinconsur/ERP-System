using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class ReceteKalemleri
{
    public int Id { get; set; }

    public int ReceteId { get; set; }

    public int BilesenUrunId { get; set; }

    public int BirimId { get; set; }

    public decimal Miktar { get; set; }

    public decimal FireOraniYuzde { get; set; }

    public virtual Urunler BilesenUrun { get; set; } = null!;

    public virtual Birimler Birim { get; set; } = null!;

    public virtual Receteler Recete { get; set; } = null!;
}

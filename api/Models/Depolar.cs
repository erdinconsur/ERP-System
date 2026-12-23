using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Depolar
{
    public int Id { get; set; }

    public string Kod { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public string BolgeTipi { get; set; } = null!;

    public bool? AktifMi { get; set; }

    public virtual ICollection<StokHareketleri> StokHareketleris { get; set; } = new List<StokHareketleri>();

    public virtual ICollection<StokPartileri> StokPartileris { get; set; } = new List<StokPartileri>();

    public virtual ICollection<UretimEmirleri> UretimEmirleris { get; set; } = new List<UretimEmirleri>();
}

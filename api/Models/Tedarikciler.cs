using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Tedarikciler
{
    public int Id { get; set; }

    public string? TedarikciKodu { get; set; }

    public string Unvan { get; set; } = null!;

    public string? VergiNo { get; set; }

    public string? Telefon { get; set; }

    public string? Eposta { get; set; }

    public string? Adres { get; set; }

    public int VadeGun { get; set; }

    public bool? OnayliMi { get; set; }

    public bool? AktifMi { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public virtual ICollection<Faturalar> Faturalars { get; set; } = new List<Faturalar>();

    public virtual ICollection<Odemeler> Odemelers { get; set; } = new List<Odemeler>();

    public virtual ICollection<SatinAlmaSiparisleri> SatinAlmaSiparisleris { get; set; } = new List<SatinAlmaSiparisleri>();

    public virtual ICollection<StokPartileri> StokPartileris { get; set; } = new List<StokPartileri>();
}

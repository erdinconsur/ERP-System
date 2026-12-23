using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Musteriler
{
    public int Id { get; set; }

    public string? MusteriKodu { get; set; }

    public string Unvan { get; set; } = null!;

    public string? VergiNo { get; set; }

    public string Kanal { get; set; } = null!;

    public decimal KrediLimiti { get; set; }

    public int VadeGun { get; set; }

    public string? Telefon { get; set; }

    public string? Eposta { get; set; }

    public string? Adres { get; set; }

    public bool? AktifMi { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public virtual ICollection<Faturalar> Faturalars { get; set; } = new List<Faturalar>();

    public virtual ICollection<Odemeler> Odemelers { get; set; } = new List<Odemeler>();

    public virtual ICollection<SatisSiparisleri> SatisSiparisleris { get; set; } = new List<SatisSiparisleri>();
}

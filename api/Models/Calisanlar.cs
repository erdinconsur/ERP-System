using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Calisanlar
{
    public int Id { get; set; }

    public string SicilNo { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public string Soyad { get; set; } = null!;

    public int DepartmanId { get; set; }

    public string Unvan { get; set; } = null!;

    public string Sinif { get; set; } = null!;

    public string Vardiya { get; set; } = null!;

    public int? KullaniciId { get; set; }

    public string? Telefon { get; set; }

    public string? Eposta { get; set; }

    public DateOnly IseGirisTr { get; set; }

    public DateOnly? IstenCikisTr { get; set; }

    public bool? AktifMi { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public virtual Departmanlar Departman { get; set; } = null!;

    public virtual ICollection<KaliteKontrolleri> KaliteKontrolleris { get; set; } = new List<KaliteKontrolleri>();

    public virtual Kullanicilar? Kullanici { get; set; }

    public virtual ICollection<StokHareketleri> StokHareketleris { get; set; } = new List<StokHareketleri>();

    public virtual ICollection<UretimEmirleri> UretimEmirleris { get; set; } = new List<UretimEmirleri>();
}

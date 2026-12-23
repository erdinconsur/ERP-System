using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Kullanicilar
{
    public int Id { get; set; }

    public string KullaniciAdi { get; set; } = null!;

    public string Eposta { get; set; } = null!;

    public string SifreOzeti { get; set; } = null!;

    public int RolId { get; set; }

    public bool? AktifMi { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public DateTime GuncellemeTr { get; set; }

    public virtual Calisanlar? Calisanlar { get; set; }

    public virtual ICollection<KaliteKontrolleri> KaliteKontrolleris { get; set; } = new List<KaliteKontrolleri>();

    public virtual Roller Rol { get; set; } = null!;

    public virtual ICollection<SatinAlmaSiparisleri> SatinAlmaSiparisleris { get; set; } = new List<SatinAlmaSiparisleri>();

    public virtual ICollection<SatisSiparisleri> SatisSiparisleris { get; set; } = new List<SatisSiparisleri>();

    public virtual ICollection<StokHareketleri> StokHareketleris { get; set; } = new List<StokHareketleri>();

    public virtual ICollection<UretimEmirleri> UretimEmirleris { get; set; } = new List<UretimEmirleri>();
}

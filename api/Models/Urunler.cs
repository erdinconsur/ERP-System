using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Urunler
{
    public int Id { get; set; }

    public string StokKodu { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public int KategoriId { get; set; }

    public string UrunTipi { get; set; } = null!;

    public int BirimId { get; set; }

    public decimal AlisFiyati { get; set; }

    public decimal SatisFiyati { get; set; }

    public decimal MinStok { get; set; }

    public bool? PartiTakibi { get; set; }

    public bool SktZorunlu { get; set; }

    public int? RafOmruGun { get; set; }

    public bool? AktifMi { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public DateTime GuncellemeTr { get; set; }

    public virtual Birimler Birim { get; set; } = null!;

    public virtual Kategoriler Kategori { get; set; } = null!;

    public virtual ICollection<ReceteKalemleri> ReceteKalemleris { get; set; } = new List<ReceteKalemleri>();

    public virtual ICollection<Receteler> Recetelers { get; set; } = new List<Receteler>();

    public virtual ICollection<SatinAlmaKalemleri> SatinAlmaKalemleris { get; set; } = new List<SatinAlmaKalemleri>();

    public virtual ICollection<SatisSiparisKalemleri> SatisSiparisKalemleris { get; set; } = new List<SatisSiparisKalemleri>();

    public virtual ICollection<StokHareketleri> StokHareketleris { get; set; } = new List<StokHareketleri>();

    public virtual ICollection<StokPartileri> StokPartileris { get; set; } = new List<StokPartileri>();

    public virtual ICollection<UretimEmirleri> UretimEmirleris { get; set; } = new List<UretimEmirleri>();

    public virtual ICollection<UretimTuketimleri> UretimTuketimleris { get; set; } = new List<UretimTuketimleri>();

    public virtual ICollection<UrunBirimDonusumleri> UrunBirimDonusumleris { get; set; } = new List<UrunBirimDonusumleri>();
}

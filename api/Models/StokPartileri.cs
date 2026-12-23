using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class StokPartileri
{
    public long Id { get; set; }

    public string PartiNo { get; set; } = null!;

    public int UrunId { get; set; }

    public int DepoId { get; set; }

    public int? TedarikciId { get; set; }

    public DateOnly? UretimTarihi { get; set; }

    public DateOnly? SktTarihi { get; set; }

    public string KaliteDurumu { get; set; } = null!;

    public decimal IlkMiktar { get; set; }

    public decimal KalanMiktar { get; set; }

    public decimal BirimMaliyet { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public virtual Depolar Depo { get; set; } = null!;

    public virtual ICollection<KaliteKontrolleri> KaliteKontrolleris { get; set; } = new List<KaliteKontrolleri>();

    public virtual ICollection<PartiSoyagaci> PartiSoyagaciAltPartis { get; set; } = new List<PartiSoyagaci>();

    public virtual ICollection<PartiSoyagaci> PartiSoyagaciUstPartis { get; set; } = new List<PartiSoyagaci>();

    public virtual ICollection<SatinAlmaKalemleri> SatinAlmaKalemleris { get; set; } = new List<SatinAlmaKalemleri>();

    public virtual ICollection<SatisSiparisKalemleri> SatisSiparisKalemleris { get; set; } = new List<SatisSiparisKalemleri>();

    public virtual ICollection<StokHareketleri> StokHareketleris { get; set; } = new List<StokHareketleri>();

    public virtual Tedarikciler? Tedarikci { get; set; }

    public virtual ICollection<UretimTuketimleri> UretimTuketimleris { get; set; } = new List<UretimTuketimleri>();

    public virtual Urunler Urun { get; set; } = null!;
}

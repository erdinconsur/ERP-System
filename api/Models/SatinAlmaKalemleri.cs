using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class SatinAlmaKalemleri
{
    public int Id { get; set; }

    public int SatinAlmaSiparisId { get; set; }

    public int UrunId { get; set; }

    public long? PartiId { get; set; }

    public decimal Miktar { get; set; }

    public decimal BirimFiyat { get; set; }

    public decimal SatirTutar { get; set; }

    public virtual StokPartileri? Parti { get; set; }

    public virtual SatinAlmaSiparisleri SatinAlmaSiparis { get; set; } = null!;

    public virtual Urunler Urun { get; set; } = null!;
}

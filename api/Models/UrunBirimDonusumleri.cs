using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class UrunBirimDonusumleri
{
    public int Id { get; set; }

    public int UrunId { get; set; }

    public int KaynakBirimId { get; set; }

    public int HedefBirimId { get; set; }

    public decimal Carpan { get; set; }

    public virtual Birimler HedefBirim { get; set; } = null!;

    public virtual Birimler KaynakBirim { get; set; } = null!;

    public virtual Urunler Urun { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class UretimTuketimleri
{
    public long Id { get; set; }

    public int UretimEmriId { get; set; }

    public int UrunId { get; set; }

    public long? PartiId { get; set; }

    public decimal KullanilanMiktar { get; set; }

    public decimal BirimMaliyet { get; set; }

    public virtual StokPartileri? Parti { get; set; }

    public virtual UretimEmirleri UretimEmri { get; set; } = null!;

    public virtual Urunler Urun { get; set; } = null!;
}

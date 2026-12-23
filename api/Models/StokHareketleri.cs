using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class StokHareketleri
{
    public long Id { get; set; }

    public int UrunId { get; set; }

    public int DepoId { get; set; }

    public long? PartiId { get; set; }

    public decimal Miktar { get; set; }

    public string HareketTipi { get; set; } = null!;

    public string? ReferansTipi { get; set; }

    public int? ReferansId { get; set; }

    public string? Aciklama { get; set; }

    public int OlusturanId { get; set; }

    public int? IslemCalisanId { get; set; }

    public DateTime OlusturmaTr { get; set; }

    public virtual Depolar Depo { get; set; } = null!;

    public virtual Calisanlar? IslemCalisan { get; set; }

    public virtual Kullanicilar Olusturan { get; set; } = null!;

    public virtual StokPartileri? Parti { get; set; }

    public virtual Urunler Urun { get; set; } = null!;
}

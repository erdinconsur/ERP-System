using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class KaliteKontrolleri
{
    public int Id { get; set; }

    public string KontrolNo { get; set; } = null!;

    public string Asama { get; set; } = null!;

    public long PartiId { get; set; }

    public decimal? BrixDegeri { get; set; }

    public decimal? PhDegeri { get; set; }

    public bool? VakumUygunMu { get; set; }

    public string Sonuc { get; set; } = null!;

    public string? Notlar { get; set; }

    public int KontrolEdenId { get; set; }

    public int? KontrolCalisanId { get; set; }

    public DateTime KontrolTr { get; set; }

    public virtual Calisanlar? KontrolCalisan { get; set; }

    public virtual Kullanicilar KontrolEden { get; set; } = null!;

    public virtual StokPartileri Parti { get; set; } = null!;
}

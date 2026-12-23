using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class UretimEmirleri
{
    public int Id { get; set; }

    public string EmirNo { get; set; } = null!;

    public int ReceteId { get; set; }

    public int HedefUrunId { get; set; }

    public int HedefDepoId { get; set; }

    public decimal PlanlananMiktar { get; set; }

    public decimal UretilenMiktar { get; set; }

    public decimal FireMiktar { get; set; }

    public string Durum { get; set; } = null!;

    public DateTime? BaslangicTr { get; set; }

    public DateTime? BitisTr { get; set; }

    public int OlusturanId { get; set; }

    public int? SorumluCalisanId { get; set; }

    public virtual Depolar HedefDepo { get; set; } = null!;

    public virtual Urunler HedefUrun { get; set; } = null!;

    public virtual Kullanicilar Olusturan { get; set; } = null!;

    public virtual Receteler Recete { get; set; } = null!;

    public virtual Calisanlar? SorumluCalisan { get; set; }

    public virtual ICollection<UretimTuketimleri> UretimTuketimleris { get; set; } = new List<UretimTuketimleri>();
}

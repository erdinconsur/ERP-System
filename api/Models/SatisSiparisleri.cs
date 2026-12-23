using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class SatisSiparisleri
{
    public int Id { get; set; }

    public string SiparisNo { get; set; } = null!;

    public int MusteriId { get; set; }

    public string Durum { get; set; } = null!;

    public decimal GenelTutar { get; set; }

    public int OlusturanId { get; set; }

    public DateTime SiparisTr { get; set; }

    public DateTime GuncellemeTr { get; set; }

    public virtual Musteriler Musteri { get; set; } = null!;

    public virtual Kullanicilar Olusturan { get; set; } = null!;

    public virtual ICollection<SatisSiparisKalemleri> SatisSiparisKalemleris { get; set; } = new List<SatisSiparisKalemleri>();
}

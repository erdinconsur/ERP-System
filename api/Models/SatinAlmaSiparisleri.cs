using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class SatinAlmaSiparisleri
{
    public int Id { get; set; }

    public string SiparisNo { get; set; } = null!;

    public int TedarikciId { get; set; }

    public string Durum { get; set; } = null!;

    public decimal GenelTutar { get; set; }

    public int OlusturanId { get; set; }

    public DateTime SiparisTr { get; set; }

    public DateTime GuncellemeTr { get; set; }

    public virtual Kullanicilar Olusturan { get; set; } = null!;

    public virtual ICollection<SatinAlmaKalemleri> SatinAlmaKalemleris { get; set; } = new List<SatinAlmaKalemleri>();

    public virtual Tedarikciler Tedarikci { get; set; } = null!;
}

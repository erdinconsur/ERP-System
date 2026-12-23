using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Receteler
{
    public int Id { get; set; }

    public int MamulUrunId { get; set; }

    public string Versiyon { get; set; } = null!;

    public decimal PartiBuyuklugu { get; set; }

    public int BirimId { get; set; }

    public bool? AktifMi { get; set; }

    public virtual Birimler Birim { get; set; } = null!;

    public virtual Urunler MamulUrun { get; set; } = null!;

    public virtual ICollection<ReceteKalemleri> ReceteKalemleris { get; set; } = new List<ReceteKalemleri>();

    public virtual ICollection<UretimEmirleri> UretimEmirleris { get; set; } = new List<UretimEmirleri>();
}

using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Odemeler
{
    public int Id { get; set; }

    public string MakbuzNo { get; set; } = null!;

    public string Yon { get; set; } = null!;

    public int? TedarikciId { get; set; }

    public int? MusteriId { get; set; }

    public int? FaturaId { get; set; }

    public string Yontem { get; set; } = null!;

    public decimal Tutar { get; set; }

    public DateTime OdemeTr { get; set; }

    public virtual Faturalar? Fatura { get; set; }

    public virtual Musteriler? Musteri { get; set; }

    public virtual Tedarikciler? Tedarikci { get; set; }
}

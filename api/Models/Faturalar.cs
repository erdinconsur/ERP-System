using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Faturalar
{
    public int Id { get; set; }

    public string FaturaNo { get; set; } = null!;

    public string Yon { get; set; } = null!;

    public int? TedarikciId { get; set; }

    public int? MusteriId { get; set; }

    public DateOnly DuzenlemeTr { get; set; }

    public DateOnly? VadeTr { get; set; }

    public decimal AraToplam { get; set; }

    public decimal KdvTutari { get; set; }

    public decimal GenelToplam { get; set; }

    public string Durum { get; set; } = null!;

    public virtual Musteriler? Musteri { get; set; }

    public virtual ICollection<Odemeler> Odemelers { get; set; } = new List<Odemeler>();

    public virtual Tedarikciler? Tedarikci { get; set; }
}

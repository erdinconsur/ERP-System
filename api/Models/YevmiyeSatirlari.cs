using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class YevmiyeSatirlari
{
    public long Id { get; set; }

    public int FisId { get; set; }

    public int HesapId { get; set; }

    public decimal Borc { get; set; }

    public decimal Alacak { get; set; }

    public virtual YevmiyeFisleri Fis { get; set; } = null!;

    public virtual HesapPlani Hesap { get; set; } = null!;
}

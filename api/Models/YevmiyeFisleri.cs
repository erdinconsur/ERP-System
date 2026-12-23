using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class YevmiyeFisleri
{
    public int Id { get; set; }

    public string FisNo { get; set; } = null!;

    public DateOnly FisTarihi { get; set; }

    public string? Aciklama { get; set; }

    public bool OnayliMi { get; set; }

    public virtual ICollection<YevmiyeSatirlari> YevmiyeSatirlaris { get; set; } = new List<YevmiyeSatirlari>();
}

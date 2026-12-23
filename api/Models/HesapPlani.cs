using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class HesapPlani
{
    public int Id { get; set; }

    public string Kod { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public string Tur { get; set; } = null!;

    public virtual ICollection<YevmiyeSatirlari> YevmiyeSatirlaris { get; set; } = new List<YevmiyeSatirlari>();
}

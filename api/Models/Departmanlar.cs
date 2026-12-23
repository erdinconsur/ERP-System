using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Departmanlar
{
    public int Id { get; set; }

    public string Kod { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public bool? AktifMi { get; set; }

    public virtual ICollection<Calisanlar> Calisanlars { get; set; } = new List<Calisanlar>();
}

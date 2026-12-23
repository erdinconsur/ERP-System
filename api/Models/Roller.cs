using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Roller
{
    public int Id { get; set; }

    public string Ad { get; set; } = null!;

    public virtual ICollection<Kullanicilar> Kullanicilars { get; set; } = new List<Kullanicilar>();
}

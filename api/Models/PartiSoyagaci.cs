using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class PartiSoyagaci
{
    public long Id { get; set; }

    public long UstPartiId { get; set; }

    public long AltPartiId { get; set; }

    public decimal TuketilenMiktar { get; set; }

    public virtual StokPartileri AltParti { get; set; } = null!;

    public virtual StokPartileri UstParti { get; set; } = null!;
}

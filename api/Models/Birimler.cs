using System;
using System.Collections.Generic;

namespace ErpApi.Models;

public partial class Birimler
{
    public int Id { get; set; }

    public string Kod { get; set; } = null!;

    public string Ad { get; set; } = null!;

    public string Boyut { get; set; } = null!;

    public virtual ICollection<ReceteKalemleri> ReceteKalemleris { get; set; } = new List<ReceteKalemleri>();

    public virtual ICollection<Receteler> Recetelers { get; set; } = new List<Receteler>();

    public virtual ICollection<UrunBirimDonusumleri> UrunBirimDonusumleriHedefBirims { get; set; } = new List<UrunBirimDonusumleri>();

    public virtual ICollection<UrunBirimDonusumleri> UrunBirimDonusumleriKaynakBirims { get; set; } = new List<UrunBirimDonusumleri>();

    public virtual ICollection<Urunler> Urunlers { get; set; } = new List<Urunler>();
}

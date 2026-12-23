using System;
using System.Collections.Generic;
using ErpApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ErpApi.Data;

public partial class ErpDbContext : DbContext
{
    public ErpDbContext(DbContextOptions<ErpDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Birimler> Birimlers { get; set; }

    public virtual DbSet<Calisanlar> Calisanlars { get; set; }

    public virtual DbSet<Departmanlar> Departmanlars { get; set; }

    public virtual DbSet<Depolar> Depolars { get; set; }

    public virtual DbSet<Faturalar> Faturalars { get; set; }

    public virtual DbSet<HesapPlani> HesapPlanis { get; set; }

    public virtual DbSet<KaliteKontrolleri> KaliteKontrolleris { get; set; }

    public virtual DbSet<Kategoriler> Kategorilers { get; set; }

    public virtual DbSet<Kullanicilar> Kullanicilars { get; set; }

    public virtual DbSet<Musteriler> Musterilers { get; set; }

    public virtual DbSet<Odemeler> Odemelers { get; set; }

    public virtual DbSet<PartiSoyagaci> PartiSoyagacis { get; set; }

    public virtual DbSet<ReceteKalemleri> ReceteKalemleris { get; set; }

    public virtual DbSet<Receteler> Recetelers { get; set; }

    public virtual DbSet<Roller> Rollers { get; set; }

    public virtual DbSet<SatinAlmaKalemleri> SatinAlmaKalemleris { get; set; }

    public virtual DbSet<SatinAlmaSiparisleri> SatinAlmaSiparisleris { get; set; }

    public virtual DbSet<SatisSiparisKalemleri> SatisSiparisKalemleris { get; set; }

    public virtual DbSet<SatisSiparisleri> SatisSiparisleris { get; set; }

    public virtual DbSet<StokHareketleri> StokHareketleris { get; set; }

    public virtual DbSet<StokPartileri> StokPartileris { get; set; }

    public virtual DbSet<Tedarikciler> Tedarikcilers { get; set; }

    public virtual DbSet<UretimEmirleri> UretimEmirleris { get; set; }

    public virtual DbSet<UretimTuketimleri> UretimTuketimleris { get; set; }

    public virtual DbSet<UrunBirimDonusumleri> UrunBirimDonusumleris { get; set; }

    public virtual DbSet<Urunler> Urunlers { get; set; }

    public virtual DbSet<YevmiyeFisleri> YevmiyeFisleris { get; set; }

    public virtual DbSet<YevmiyeSatirlari> YevmiyeSatirlaris { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_unicode_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Birimler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("birimler");

            entity.HasIndex(e => e.Kod, "kod").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
            entity.Property(e => e.Boyut)
                .HasColumnType("enum('Agirlik','Hacim','Adet')")
                .HasColumnName("boyut");
            entity.Property(e => e.Kod)
                .HasMaxLength(20)
                .HasColumnName("kod");
        });

        modelBuilder.Entity<Calisanlar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("calisanlar");

            entity.HasIndex(e => e.DepartmanId, "idx_calisan_departman");

            entity.HasIndex(e => e.Sinif, "idx_calisan_sinif");

            entity.HasIndex(e => e.KullaniciId, "kullanici_id").IsUnique();

            entity.HasIndex(e => e.SicilNo, "sicil_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(80)
                .HasColumnName("ad");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.DepartmanId)
                .HasColumnType("int(11)")
                .HasColumnName("departman_id");
            entity.Property(e => e.Eposta)
                .HasMaxLength(150)
                .HasColumnName("eposta");
            entity.Property(e => e.IseGirisTr).HasColumnName("ise_giris_tr");
            entity.Property(e => e.IstenCikisTr).HasColumnName("isten_cikis_tr");
            entity.Property(e => e.KullaniciId)
                .HasColumnType("int(11)")
                .HasColumnName("kullanici_id");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.SicilNo)
                .HasMaxLength(30)
                .HasColumnName("sicil_no");
            entity.Property(e => e.Sinif)
                .HasDefaultValueSql("'MaviYaka'")
                .HasColumnType("enum('MaviYaka','BeyazYaka','Yonetim')")
                .HasColumnName("sinif");
            entity.Property(e => e.Soyad)
                .HasMaxLength(80)
                .HasColumnName("soyad");
            entity.Property(e => e.Telefon)
                .HasMaxLength(30)
                .HasColumnName("telefon");
            entity.Property(e => e.Unvan)
                .HasMaxLength(100)
                .HasColumnName("unvan");
            entity.Property(e => e.Vardiya)
                .HasDefaultValueSql("'Gunduz'")
                .HasColumnType("enum('Gunduz','Aksam','Gece','Esnek')")
                .HasColumnName("vardiya");

            entity.HasOne(d => d.Departman).WithMany(p => p.Calisanlars)
                .HasForeignKey(d => d.DepartmanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_calisan_departman");

            entity.HasOne(d => d.Kullanici).WithOne(p => p.Calisanlar)
                .HasForeignKey<Calisanlar>(d => d.KullaniciId)
                .HasConstraintName("fk_calisan_kullanici");
        });

        modelBuilder.Entity<Departmanlar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("departmanlar");

            entity.HasIndex(e => e.Kod, "kod").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(100)
                .HasColumnName("ad");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.Kod)
                .HasMaxLength(20)
                .HasColumnName("kod");
        });

        modelBuilder.Entity<Depolar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("depolar");

            entity.HasIndex(e => e.Kod, "kod").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(100)
                .HasColumnName("ad");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.BolgeTipi)
                .HasColumnType("enum('Hammadde','Ambalaj','Karantina','Mamul','Fire')")
                .HasColumnName("bolge_tipi");
            entity.Property(e => e.Kod)
                .HasMaxLength(30)
                .HasColumnName("kod");
        });

        modelBuilder.Entity<Faturalar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("faturalar");

            entity.HasIndex(e => e.FaturaNo, "fatura_no").IsUnique();

            entity.HasIndex(e => e.MusteriId, "fk_fatura_musteri");

            entity.HasIndex(e => e.TedarikciId, "fk_fatura_tedarikci");

            entity.HasIndex(e => new { e.VadeTr, e.Durum }, "idx_fatura_vade");

            entity.HasIndex(e => new { e.Yon, e.Durum }, "idx_fatura_yon_durum");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AraToplam)
                .HasPrecision(18, 2)
                .HasColumnName("ara_toplam");
            entity.Property(e => e.Durum)
                .HasDefaultValueSql("'Taslak'")
                .HasColumnType("enum('Taslak','Kesildi','KismiOdendi','Odendi','Iptal')")
                .HasColumnName("durum");
            entity.Property(e => e.DuzenlemeTr).HasColumnName("duzenleme_tr");
            entity.Property(e => e.FaturaNo)
                .HasMaxLength(40)
                .HasColumnName("fatura_no");
            entity.Property(e => e.GenelToplam)
                .HasPrecision(18, 2)
                .HasColumnName("genel_toplam");
            entity.Property(e => e.KdvTutari)
                .HasPrecision(18, 2)
                .HasColumnName("kdv_tutari");
            entity.Property(e => e.MusteriId)
                .HasColumnType("int(11)")
                .HasColumnName("musteri_id");
            entity.Property(e => e.TedarikciId)
                .HasColumnType("int(11)")
                .HasColumnName("tedarikci_id");
            entity.Property(e => e.VadeTr).HasColumnName("vade_tr");
            entity.Property(e => e.Yon)
                .HasColumnType("enum('Alis','Satis')")
                .HasColumnName("yon");

            entity.HasOne(d => d.Musteri).WithMany(p => p.Faturalars)
                .HasForeignKey(d => d.MusteriId)
                .HasConstraintName("fk_fatura_musteri");

            entity.HasOne(d => d.Tedarikci).WithMany(p => p.Faturalars)
                .HasForeignKey(d => d.TedarikciId)
                .HasConstraintName("fk_fatura_tedarikci");
        });

        modelBuilder.Entity<HesapPlani>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("hesap_plani");

            entity.HasIndex(e => e.Kod, "kod").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(150)
                .HasColumnName("ad");
            entity.Property(e => e.Kod)
                .HasMaxLength(20)
                .HasColumnName("kod");
            entity.Property(e => e.Tur)
                .HasColumnType("enum('Varlik','Kaynak','Gelir','Gider')")
                .HasColumnName("tur");
        });

        modelBuilder.Entity<KaliteKontrolleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("kalite_kontrolleri");

            entity.HasIndex(e => e.KontrolCalisanId, "fk_kk_kontrol_calisan");

            entity.HasIndex(e => e.KontrolEdenId, "fk_kk_kullanici");

            entity.HasIndex(e => e.PartiId, "idx_kk_parti");

            entity.HasIndex(e => e.Sonuc, "idx_kk_sonuc");

            entity.HasIndex(e => e.KontrolTr, "idx_kk_tarih");

            entity.HasIndex(e => e.KontrolNo, "kontrol_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Asama)
                .HasColumnType("enum('Girdi','UretimIci','Final')")
                .HasColumnName("asama");
            entity.Property(e => e.BrixDegeri)
                .HasPrecision(6, 2)
                .HasColumnName("brix_degeri");
            entity.Property(e => e.KontrolCalisanId)
                .HasColumnType("int(11)")
                .HasColumnName("kontrol_calisan_id");
            entity.Property(e => e.KontrolEdenId)
                .HasColumnType("int(11)")
                .HasColumnName("kontrol_eden_id");
            entity.Property(e => e.KontrolNo)
                .HasMaxLength(30)
                .HasColumnName("kontrol_no");
            entity.Property(e => e.KontrolTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("kontrol_tr");
            entity.Property(e => e.Notlar)
                .HasMaxLength(500)
                .HasColumnName("notlar");
            entity.Property(e => e.PartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("parti_id");
            entity.Property(e => e.PhDegeri)
                .HasPrecision(4, 2)
                .HasColumnName("ph_degeri");
            entity.Property(e => e.Sonuc)
                .HasDefaultValueSql("'Beklemede'")
                .HasColumnType("enum('Beklemede','Gecti','Kaldi','Sartli')")
                .HasColumnName("sonuc");
            entity.Property(e => e.VakumUygunMu).HasColumnName("vakum_uygun_mu");

            entity.HasOne(d => d.KontrolCalisan).WithMany(p => p.KaliteKontrolleris)
                .HasForeignKey(d => d.KontrolCalisanId)
                .HasConstraintName("fk_kk_kontrol_calisan");

            entity.HasOne(d => d.KontrolEden).WithMany(p => p.KaliteKontrolleris)
                .HasForeignKey(d => d.KontrolEdenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kk_kullanici");

            entity.HasOne(d => d.Parti).WithMany(p => p.KaliteKontrolleris)
                .HasForeignKey(d => d.PartiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kk_parti");
        });

        modelBuilder.Entity<Kategoriler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("kategoriler");

            entity.HasIndex(e => e.UstId, "fk_kategoriler_ust");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(100)
                .HasColumnName("ad");
            entity.Property(e => e.Tur)
                .HasDefaultValueSql("'Mamul'")
                .HasColumnType("enum('Hammadde','Ambalaj','YariMamul','Mamul')")
                .HasColumnName("tur");
            entity.Property(e => e.UstId)
                .HasColumnType("int(11)")
                .HasColumnName("ust_id");

            entity.HasOne(d => d.Ust).WithMany(p => p.InverseUst)
                .HasForeignKey(d => d.UstId)
                .HasConstraintName("fk_kategoriler_ust");
        });

        modelBuilder.Entity<Kullanicilar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("kullanicilar");

            entity.HasIndex(e => e.Eposta, "eposta").IsUnique();

            entity.HasIndex(e => e.RolId, "fk_kullanicilar_rol");

            entity.HasIndex(e => e.KullaniciAdi, "kullanici_adi").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.Eposta)
                .HasMaxLength(150)
                .HasColumnName("eposta");
            entity.Property(e => e.GuncellemeTr)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("guncelleme_tr");
            entity.Property(e => e.KullaniciAdi)
                .HasMaxLength(50)
                .HasColumnName("kullanici_adi");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.RolId)
                .HasColumnType("int(11)")
                .HasColumnName("rol_id");
            entity.Property(e => e.SifreOzeti)
                .HasMaxLength(255)
                .HasColumnName("sifre_ozeti");

            entity.HasOne(d => d.Rol).WithMany(p => p.Kullanicilars)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_kullanicilar_rol");
        });

        modelBuilder.Entity<Musteriler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("musteriler");

            entity.HasIndex(e => e.MusteriKodu, "musteri_kodu").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Adres)
                .HasMaxLength(500)
                .HasColumnName("adres");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.Eposta)
                .HasMaxLength(150)
                .HasColumnName("eposta");
            entity.Property(e => e.Kanal)
                .HasDefaultValueSql("'Toptan'")
                .HasColumnType("enum('Perakende','Toptan','Horeca','Ihracat')")
                .HasColumnName("kanal");
            entity.Property(e => e.KrediLimiti)
                .HasPrecision(18, 2)
                .HasColumnName("kredi_limiti");
            entity.Property(e => e.MusteriKodu)
                .HasMaxLength(30)
                .HasColumnName("musteri_kodu");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.Telefon)
                .HasMaxLength(30)
                .HasColumnName("telefon");
            entity.Property(e => e.Unvan)
                .HasMaxLength(200)
                .HasColumnName("unvan");
            entity.Property(e => e.VadeGun)
                .HasColumnType("int(11)")
                .HasColumnName("vade_gun");
            entity.Property(e => e.VergiNo)
                .HasMaxLength(20)
                .HasColumnName("vergi_no");
        });

        modelBuilder.Entity<Odemeler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("odemeler");

            entity.HasIndex(e => e.FaturaId, "fk_odeme_fatura");

            entity.HasIndex(e => e.MusteriId, "fk_odeme_musteri");

            entity.HasIndex(e => e.TedarikciId, "fk_odeme_tedarikci");

            entity.HasIndex(e => e.Yon, "idx_odeme_yon");

            entity.HasIndex(e => e.MakbuzNo, "makbuz_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.FaturaId)
                .HasColumnType("int(11)")
                .HasColumnName("fatura_id");
            entity.Property(e => e.MakbuzNo)
                .HasMaxLength(40)
                .HasColumnName("makbuz_no");
            entity.Property(e => e.MusteriId)
                .HasColumnType("int(11)")
                .HasColumnName("musteri_id");
            entity.Property(e => e.OdemeTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("odeme_tr");
            entity.Property(e => e.TedarikciId)
                .HasColumnType("int(11)")
                .HasColumnName("tedarikci_id");
            entity.Property(e => e.Tutar)
                .HasPrecision(18, 2)
                .HasColumnName("tutar");
            entity.Property(e => e.Yon)
                .HasColumnType("enum('Tahsilat','Odeme')")
                .HasColumnName("yon");
            entity.Property(e => e.Yontem)
                .HasColumnType("enum('Nakit','Havale','Cek','Kart')")
                .HasColumnName("yontem");

            entity.HasOne(d => d.Fatura).WithMany(p => p.Odemelers)
                .HasForeignKey(d => d.FaturaId)
                .HasConstraintName("fk_odeme_fatura");

            entity.HasOne(d => d.Musteri).WithMany(p => p.Odemelers)
                .HasForeignKey(d => d.MusteriId)
                .HasConstraintName("fk_odeme_musteri");

            entity.HasOne(d => d.Tedarikci).WithMany(p => p.Odemelers)
                .HasForeignKey(d => d.TedarikciId)
                .HasConstraintName("fk_odeme_tedarikci");
        });

        modelBuilder.Entity<PartiSoyagaci>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("parti_soyagaci");

            entity.HasIndex(e => e.UstPartiId, "fk_ps_ust");

            entity.HasIndex(e => e.AltPartiId, "idx_ps_alt");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.AltPartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("alt_parti_id");
            entity.Property(e => e.TuketilenMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("tuketilen_miktar");
            entity.Property(e => e.UstPartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("ust_parti_id");

            entity.HasOne(d => d.AltParti).WithMany(p => p.PartiSoyagaciAltPartis)
                .HasForeignKey(d => d.AltPartiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ps_alt");

            entity.HasOne(d => d.UstParti).WithMany(p => p.PartiSoyagaciUstPartis)
                .HasForeignKey(d => d.UstPartiId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ps_ust");
        });

        modelBuilder.Entity<ReceteKalemleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("recete_kalemleri");

            entity.HasIndex(e => e.BirimId, "fk_rk_birim");

            entity.HasIndex(e => e.BilesenUrunId, "fk_rk_urun");

            entity.HasIndex(e => e.ReceteId, "idx_rk_recete");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BilesenUrunId)
                .HasColumnType("int(11)")
                .HasColumnName("bilesen_urun_id");
            entity.Property(e => e.BirimId)
                .HasColumnType("int(11)")
                .HasColumnName("birim_id");
            entity.Property(e => e.FireOraniYuzde)
                .HasPrecision(5, 2)
                .HasColumnName("fire_orani_yuzde");
            entity.Property(e => e.Miktar)
                .HasPrecision(18, 3)
                .HasColumnName("miktar");
            entity.Property(e => e.ReceteId)
                .HasColumnType("int(11)")
                .HasColumnName("recete_id");

            entity.HasOne(d => d.BilesenUrun).WithMany(p => p.ReceteKalemleris)
                .HasForeignKey(d => d.BilesenUrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rk_urun");

            entity.HasOne(d => d.Birim).WithMany(p => p.ReceteKalemleris)
                .HasForeignKey(d => d.BirimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_rk_birim");

            entity.HasOne(d => d.Recete).WithMany(p => p.ReceteKalemleris)
                .HasForeignKey(d => d.ReceteId)
                .HasConstraintName("fk_rk_recete");
        });

        modelBuilder.Entity<Receteler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("receteler");

            entity.HasIndex(e => e.BirimId, "fk_recete_birim");

            entity.HasIndex(e => new { e.MamulUrunId, e.Versiyon }, "uq_recete_mamul_versiyon").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.BirimId)
                .HasColumnType("int(11)")
                .HasColumnName("birim_id");
            entity.Property(e => e.MamulUrunId)
                .HasColumnType("int(11)")
                .HasColumnName("mamul_urun_id");
            entity.Property(e => e.PartiBuyuklugu)
                .HasPrecision(18, 3)
                .HasColumnName("parti_buyuklugu");
            entity.Property(e => e.Versiyon)
                .HasMaxLength(20)
                .HasDefaultValueSql("'v1'")
                .HasColumnName("versiyon");

            entity.HasOne(d => d.Birim).WithMany(p => p.Recetelers)
                .HasForeignKey(d => d.BirimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recete_birim");

            entity.HasOne(d => d.MamulUrun).WithMany(p => p.Recetelers)
                .HasForeignKey(d => d.MamulUrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recete_urun");
        });

        modelBuilder.Entity<Roller>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roller");

            entity.HasIndex(e => e.Ad, "ad").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .HasColumnName("ad");
        });

        modelBuilder.Entity<SatinAlmaKalemleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("satin_alma_kalemleri");

            entity.HasIndex(e => e.PartiId, "fk_sak_parti");

            entity.HasIndex(e => e.UrunId, "fk_sak_urun");

            entity.HasIndex(e => e.SatinAlmaSiparisId, "idx_sak_siparis");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BirimFiyat)
                .HasPrecision(18, 2)
                .HasColumnName("birim_fiyat");
            entity.Property(e => e.Miktar)
                .HasPrecision(18, 3)
                .HasColumnName("miktar");
            entity.Property(e => e.PartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("parti_id");
            entity.Property(e => e.SatinAlmaSiparisId)
                .HasColumnType("int(11)")
                .HasColumnName("satin_alma_siparis_id");
            entity.Property(e => e.SatirTutar)
                .HasPrecision(18, 2)
                .HasColumnName("satir_tutar");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.Parti).WithMany(p => p.SatinAlmaKalemleris)
                .HasForeignKey(d => d.PartiId)
                .HasConstraintName("fk_sak_parti");

            entity.HasOne(d => d.SatinAlmaSiparis).WithMany(p => p.SatinAlmaKalemleris)
                .HasForeignKey(d => d.SatinAlmaSiparisId)
                .HasConstraintName("fk_sak_siparis");

            entity.HasOne(d => d.Urun).WithMany(p => p.SatinAlmaKalemleris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sak_urun");
        });

        modelBuilder.Entity<SatinAlmaSiparisleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("satin_alma_siparisleri");

            entity.HasIndex(e => e.OlusturanId, "fk_sas_kullanici");

            entity.HasIndex(e => e.Durum, "idx_sas_durum");

            entity.HasIndex(e => e.TedarikciId, "idx_sas_tedarikci");

            entity.HasIndex(e => e.SiparisNo, "siparis_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Durum)
                .HasDefaultValueSql("'Taslak'")
                .HasColumnType("enum('Taslak','SiparisVerildi','TeslimAlindi','Iptal')")
                .HasColumnName("durum");
            entity.Property(e => e.GenelTutar)
                .HasPrecision(18, 2)
                .HasColumnName("genel_tutar");
            entity.Property(e => e.GuncellemeTr)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("guncelleme_tr");
            entity.Property(e => e.OlusturanId)
                .HasColumnType("int(11)")
                .HasColumnName("olusturan_id");
            entity.Property(e => e.SiparisNo)
                .HasMaxLength(30)
                .HasColumnName("siparis_no");
            entity.Property(e => e.SiparisTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("siparis_tr");
            entity.Property(e => e.TedarikciId)
                .HasColumnType("int(11)")
                .HasColumnName("tedarikci_id");

            entity.HasOne(d => d.Olusturan).WithMany(p => p.SatinAlmaSiparisleris)
                .HasForeignKey(d => d.OlusturanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sas_kullanici");

            entity.HasOne(d => d.Tedarikci).WithMany(p => p.SatinAlmaSiparisleris)
                .HasForeignKey(d => d.TedarikciId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sas_tedarikci");
        });

        modelBuilder.Entity<SatisSiparisKalemleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("satis_siparis_kalemleri");

            entity.HasIndex(e => e.PartiId, "fk_ssk_parti");

            entity.HasIndex(e => e.UrunId, "fk_ssk_urun");

            entity.HasIndex(e => e.SatisSiparisId, "idx_ssk_siparis");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BirimFiyat)
                .HasPrecision(18, 2)
                .HasColumnName("birim_fiyat");
            entity.Property(e => e.Miktar)
                .HasPrecision(18, 3)
                .HasColumnName("miktar");
            entity.Property(e => e.PartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("parti_id");
            entity.Property(e => e.SatirTutar)
                .HasPrecision(18, 2)
                .HasColumnName("satir_tutar");
            entity.Property(e => e.SatisSiparisId)
                .HasColumnType("int(11)")
                .HasColumnName("satis_siparis_id");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.Parti).WithMany(p => p.SatisSiparisKalemleris)
                .HasForeignKey(d => d.PartiId)
                .HasConstraintName("fk_ssk_parti");

            entity.HasOne(d => d.SatisSiparis).WithMany(p => p.SatisSiparisKalemleris)
                .HasForeignKey(d => d.SatisSiparisId)
                .HasConstraintName("fk_ssk_siparis");

            entity.HasOne(d => d.Urun).WithMany(p => p.SatisSiparisKalemleris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ssk_urun");
        });

        modelBuilder.Entity<SatisSiparisleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("satis_siparisleri");

            entity.HasIndex(e => e.OlusturanId, "fk_ss_kullanici");

            entity.HasIndex(e => e.Durum, "idx_ss_durum");

            entity.HasIndex(e => e.MusteriId, "idx_ss_musteri");

            entity.HasIndex(e => e.SiparisNo, "siparis_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Durum)
                .HasDefaultValueSql("'Taslak'")
                .HasColumnType("enum('Taslak','Onaylandi','SevkEdildi','Iptal')")
                .HasColumnName("durum");
            entity.Property(e => e.GenelTutar)
                .HasPrecision(18, 2)
                .HasColumnName("genel_tutar");
            entity.Property(e => e.GuncellemeTr)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("guncelleme_tr");
            entity.Property(e => e.MusteriId)
                .HasColumnType("int(11)")
                .HasColumnName("musteri_id");
            entity.Property(e => e.OlusturanId)
                .HasColumnType("int(11)")
                .HasColumnName("olusturan_id");
            entity.Property(e => e.SiparisNo)
                .HasMaxLength(30)
                .HasColumnName("siparis_no");
            entity.Property(e => e.SiparisTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("siparis_tr");

            entity.HasOne(d => d.Musteri).WithMany(p => p.SatisSiparisleris)
                .HasForeignKey(d => d.MusteriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ss_musteri");

            entity.HasOne(d => d.Olusturan).WithMany(p => p.SatisSiparisleris)
                .HasForeignKey(d => d.OlusturanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ss_kullanici");
        });

        modelBuilder.Entity<StokHareketleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("stok_hareketleri");

            entity.HasIndex(e => e.DepoId, "fk_sh_depo");

            entity.HasIndex(e => e.IslemCalisanId, "fk_sh_islem_calisan");

            entity.HasIndex(e => e.OlusturanId, "fk_sh_kullanici");

            entity.HasIndex(e => e.PartiId, "fk_sh_parti");

            entity.HasIndex(e => new { e.ReferansTipi, e.ReferansId }, "idx_sh_referans");

            entity.HasIndex(e => e.OlusturmaTr, "idx_sh_tarih");

            entity.HasIndex(e => new { e.UrunId, e.DepoId }, "idx_sh_urun_depo");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(255)
                .HasColumnName("aciklama");
            entity.Property(e => e.DepoId)
                .HasColumnType("int(11)")
                .HasColumnName("depo_id");
            entity.Property(e => e.HareketTipi)
                .HasColumnType("enum('AlimGiris','SatisCikis','SatisIptal','Iade','SayimDuzeltme','UretimTuketim','UretimCikis','Fire','Karantina','SerbestBirakma')")
                .HasColumnName("hareket_tipi");
            entity.Property(e => e.IslemCalisanId)
                .HasColumnType("int(11)")
                .HasColumnName("islem_calisan_id");
            entity.Property(e => e.Miktar)
                .HasPrecision(18, 3)
                .HasColumnName("miktar");
            entity.Property(e => e.OlusturanId)
                .HasColumnType("int(11)")
                .HasColumnName("olusturan_id");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.PartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("parti_id");
            entity.Property(e => e.ReferansId)
                .HasColumnType("int(11)")
                .HasColumnName("referans_id");
            entity.Property(e => e.ReferansTipi)
                .HasColumnType("enum('SatisSiparis','SatinAlmaSiparis','UretimEmri','KaliteKontrol')")
                .HasColumnName("referans_tipi");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.Depo).WithMany(p => p.StokHareketleris)
                .HasForeignKey(d => d.DepoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sh_depo");

            entity.HasOne(d => d.IslemCalisan).WithMany(p => p.StokHareketleris)
                .HasForeignKey(d => d.IslemCalisanId)
                .HasConstraintName("fk_sh_islem_calisan");

            entity.HasOne(d => d.Olusturan).WithMany(p => p.StokHareketleris)
                .HasForeignKey(d => d.OlusturanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sh_kullanici");

            entity.HasOne(d => d.Parti).WithMany(p => p.StokHareketleris)
                .HasForeignKey(d => d.PartiId)
                .HasConstraintName("fk_sh_parti");

            entity.HasOne(d => d.Urun).WithMany(p => p.StokHareketleris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_sh_urun");
        });

        modelBuilder.Entity<StokPartileri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("stok_partileri");

            entity.HasIndex(e => e.DepoId, "fk_parti_depo");

            entity.HasIndex(e => e.TedarikciId, "fk_parti_tedarikci");

            entity.HasIndex(e => new { e.UrunId, e.KaliteDurumu, e.SktTarihi }, "idx_parti_fefo");

            entity.HasIndex(e => e.PartiNo, "parti_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.BirimMaliyet)
                .HasPrecision(18, 4)
                .HasColumnName("birim_maliyet");
            entity.Property(e => e.DepoId)
                .HasColumnType("int(11)")
                .HasColumnName("depo_id");
            entity.Property(e => e.IlkMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("ilk_miktar");
            entity.Property(e => e.KalanMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("kalan_miktar");
            entity.Property(e => e.KaliteDurumu)
                .HasDefaultValueSql("'Beklemede'")
                .HasColumnType("enum('Beklemede','Karantina','Onayli','Red')")
                .HasColumnName("kalite_durumu");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.PartiNo)
                .HasMaxLength(60)
                .HasColumnName("parti_no");
            entity.Property(e => e.SktTarihi).HasColumnName("skt_tarihi");
            entity.Property(e => e.TedarikciId)
                .HasColumnType("int(11)")
                .HasColumnName("tedarikci_id");
            entity.Property(e => e.UretimTarihi).HasColumnName("uretim_tarihi");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.Depo).WithMany(p => p.StokPartileris)
                .HasForeignKey(d => d.DepoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_parti_depo");

            entity.HasOne(d => d.Tedarikci).WithMany(p => p.StokPartileris)
                .HasForeignKey(d => d.TedarikciId)
                .HasConstraintName("fk_parti_tedarikci");

            entity.HasOne(d => d.Urun).WithMany(p => p.StokPartileris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_parti_urun");
        });

        modelBuilder.Entity<Tedarikciler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tedarikciler");

            entity.HasIndex(e => e.TedarikciKodu, "tedarikci_kodu").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Adres)
                .HasMaxLength(500)
                .HasColumnName("adres");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.Eposta)
                .HasMaxLength(150)
                .HasColumnName("eposta");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.OnayliMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("onayli_mi");
            entity.Property(e => e.TedarikciKodu)
                .HasMaxLength(30)
                .HasColumnName("tedarikci_kodu");
            entity.Property(e => e.Telefon)
                .HasMaxLength(30)
                .HasColumnName("telefon");
            entity.Property(e => e.Unvan)
                .HasMaxLength(200)
                .HasColumnName("unvan");
            entity.Property(e => e.VadeGun)
                .HasDefaultValueSql("'30'")
                .HasColumnType("int(11)")
                .HasColumnName("vade_gun");
            entity.Property(e => e.VergiNo)
                .HasMaxLength(20)
                .HasColumnName("vergi_no");
        });

        modelBuilder.Entity<UretimEmirleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("uretim_emirleri");

            entity.HasIndex(e => e.EmirNo, "emir_no").IsUnique();

            entity.HasIndex(e => e.HedefDepoId, "fk_ue_depo");

            entity.HasIndex(e => e.OlusturanId, "fk_ue_kullanici");

            entity.HasIndex(e => e.ReceteId, "fk_ue_recete");

            entity.HasIndex(e => e.SorumluCalisanId, "fk_ue_sorumlu_calisan");

            entity.HasIndex(e => e.HedefUrunId, "fk_ue_urun");

            entity.HasIndex(e => e.Durum, "idx_ue_durum");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.BaslangicTr)
                .HasColumnType("datetime")
                .HasColumnName("baslangic_tr");
            entity.Property(e => e.BitisTr)
                .HasColumnType("datetime")
                .HasColumnName("bitis_tr");
            entity.Property(e => e.Durum)
                .HasDefaultValueSql("'Taslak'")
                .HasColumnType("enum('Taslak','DevamEdiyor','Tamamlandi','Iptal')")
                .HasColumnName("durum");
            entity.Property(e => e.EmirNo)
                .HasMaxLength(30)
                .HasColumnName("emir_no");
            entity.Property(e => e.FireMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("fire_miktar");
            entity.Property(e => e.HedefDepoId)
                .HasColumnType("int(11)")
                .HasColumnName("hedef_depo_id");
            entity.Property(e => e.HedefUrunId)
                .HasColumnType("int(11)")
                .HasColumnName("hedef_urun_id");
            entity.Property(e => e.OlusturanId)
                .HasColumnType("int(11)")
                .HasColumnName("olusturan_id");
            entity.Property(e => e.PlanlananMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("planlanan_miktar");
            entity.Property(e => e.ReceteId)
                .HasColumnType("int(11)")
                .HasColumnName("recete_id");
            entity.Property(e => e.SorumluCalisanId)
                .HasColumnType("int(11)")
                .HasColumnName("sorumlu_calisan_id");
            entity.Property(e => e.UretilenMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("uretilen_miktar");

            entity.HasOne(d => d.HedefDepo).WithMany(p => p.UretimEmirleris)
                .HasForeignKey(d => d.HedefDepoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ue_depo");

            entity.HasOne(d => d.HedefUrun).WithMany(p => p.UretimEmirleris)
                .HasForeignKey(d => d.HedefUrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ue_urun");

            entity.HasOne(d => d.Olusturan).WithMany(p => p.UretimEmirleris)
                .HasForeignKey(d => d.OlusturanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ue_kullanici");

            entity.HasOne(d => d.Recete).WithMany(p => p.UretimEmirleris)
                .HasForeignKey(d => d.ReceteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ue_recete");

            entity.HasOne(d => d.SorumluCalisan).WithMany(p => p.UretimEmirleris)
                .HasForeignKey(d => d.SorumluCalisanId)
                .HasConstraintName("fk_ue_sorumlu_calisan");
        });

        modelBuilder.Entity<UretimTuketimleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("uretim_tuketimleri");

            entity.HasIndex(e => e.PartiId, "fk_ut_parti");

            entity.HasIndex(e => e.UrunId, "fk_ut_urun");

            entity.HasIndex(e => e.UretimEmriId, "idx_ut_emir");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.BirimMaliyet)
                .HasPrecision(18, 4)
                .HasColumnName("birim_maliyet");
            entity.Property(e => e.KullanilanMiktar)
                .HasPrecision(18, 3)
                .HasColumnName("kullanilan_miktar");
            entity.Property(e => e.PartiId)
                .HasColumnType("bigint(20)")
                .HasColumnName("parti_id");
            entity.Property(e => e.UretimEmriId)
                .HasColumnType("int(11)")
                .HasColumnName("uretim_emri_id");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.Parti).WithMany(p => p.UretimTuketimleris)
                .HasForeignKey(d => d.PartiId)
                .HasConstraintName("fk_ut_parti");

            entity.HasOne(d => d.UretimEmri).WithMany(p => p.UretimTuketimleris)
                .HasForeignKey(d => d.UretimEmriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ut_emir");

            entity.HasOne(d => d.Urun).WithMany(p => p.UretimTuketimleris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ut_urun");
        });

        modelBuilder.Entity<UrunBirimDonusumleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("urun_birim_donusumleri");

            entity.HasIndex(e => e.HedefBirimId, "fk_ubd_hedef");

            entity.HasIndex(e => e.KaynakBirimId, "fk_ubd_kaynak");

            entity.HasIndex(e => new { e.UrunId, e.KaynakBirimId, e.HedefBirimId }, "uq_ubd_eslesme").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Carpan)
                .HasPrecision(18, 6)
                .HasColumnName("carpan");
            entity.Property(e => e.HedefBirimId)
                .HasColumnType("int(11)")
                .HasColumnName("hedef_birim_id");
            entity.Property(e => e.KaynakBirimId)
                .HasColumnType("int(11)")
                .HasColumnName("kaynak_birim_id");
            entity.Property(e => e.UrunId)
                .HasColumnType("int(11)")
                .HasColumnName("urun_id");

            entity.HasOne(d => d.HedefBirim).WithMany(p => p.UrunBirimDonusumleriHedefBirims)
                .HasForeignKey(d => d.HedefBirimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ubd_hedef");

            entity.HasOne(d => d.KaynakBirim).WithMany(p => p.UrunBirimDonusumleriKaynakBirims)
                .HasForeignKey(d => d.KaynakBirimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ubd_kaynak");

            entity.HasOne(d => d.Urun).WithMany(p => p.UrunBirimDonusumleris)
                .HasForeignKey(d => d.UrunId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ubd_urun");
        });

        modelBuilder.Entity<Urunler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("urunler");

            entity.HasIndex(e => e.BirimId, "fk_urunler_birim");

            entity.HasIndex(e => e.KategoriId, "fk_urunler_kategori");

            entity.HasIndex(e => new { e.UrunTipi, e.AktifMi }, "idx_urunler_tip_aktif");

            entity.HasIndex(e => e.StokKodu, "stok_kodu").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(200)
                .HasColumnName("ad");
            entity.Property(e => e.AktifMi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("aktif_mi");
            entity.Property(e => e.AlisFiyati)
                .HasPrecision(18, 2)
                .HasColumnName("alis_fiyati");
            entity.Property(e => e.BirimId)
                .HasColumnType("int(11)")
                .HasColumnName("birim_id");
            entity.Property(e => e.GuncellemeTr)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("guncelleme_tr");
            entity.Property(e => e.KategoriId)
                .HasColumnType("int(11)")
                .HasColumnName("kategori_id");
            entity.Property(e => e.MinStok)
                .HasPrecision(18, 3)
                .HasColumnName("min_stok");
            entity.Property(e => e.OlusturmaTr)
                .HasDefaultValueSql("current_timestamp()")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tr");
            entity.Property(e => e.PartiTakibi)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("parti_takibi");
            entity.Property(e => e.RafOmruGun)
                .HasColumnType("int(11)")
                .HasColumnName("raf_omru_gun");
            entity.Property(e => e.SatisFiyati)
                .HasPrecision(18, 2)
                .HasColumnName("satis_fiyati");
            entity.Property(e => e.SktZorunlu).HasColumnName("skt_zorunlu");
            entity.Property(e => e.StokKodu)
                .HasMaxLength(50)
                .HasColumnName("stok_kodu");
            entity.Property(e => e.UrunTipi)
                .HasDefaultValueSql("'Mamul'")
                .HasColumnType("enum('Hammadde','Ambalaj','YariMamul','Mamul')")
                .HasColumnName("urun_tipi");

            entity.HasOne(d => d.Birim).WithMany(p => p.Urunlers)
                .HasForeignKey(d => d.BirimId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_urunler_birim");

            entity.HasOne(d => d.Kategori).WithMany(p => p.Urunlers)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_urunler_kategori");
        });

        modelBuilder.Entity<YevmiyeFisleri>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("yevmiye_fisleri");

            entity.HasIndex(e => e.FisNo, "fis_no").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("id");
            entity.Property(e => e.Aciklama)
                .HasMaxLength(255)
                .HasColumnName("aciklama");
            entity.Property(e => e.FisNo)
                .HasMaxLength(40)
                .HasColumnName("fis_no");
            entity.Property(e => e.FisTarihi).HasColumnName("fis_tarihi");
            entity.Property(e => e.OnayliMi).HasColumnName("onayli_mi");
        });

        modelBuilder.Entity<YevmiyeSatirlari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("yevmiye_satirlari");

            entity.HasIndex(e => e.HesapId, "fk_ys_hesap");

            entity.HasIndex(e => e.FisId, "idx_ys_fis");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Alacak)
                .HasPrecision(18, 2)
                .HasColumnName("alacak");
            entity.Property(e => e.Borc)
                .HasPrecision(18, 2)
                .HasColumnName("borc");
            entity.Property(e => e.FisId)
                .HasColumnType("int(11)")
                .HasColumnName("fis_id");
            entity.Property(e => e.HesapId)
                .HasColumnType("int(11)")
                .HasColumnName("hesap_id");

            entity.HasOne(d => d.Fis).WithMany(p => p.YevmiyeSatirlaris)
                .HasForeignKey(d => d.FisId)
                .HasConstraintName("fk_ys_fis");

            entity.HasOne(d => d.Hesap).WithMany(p => p.YevmiyeSatirlaris)
                .HasForeignKey(d => d.HesapId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ys_hesap");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

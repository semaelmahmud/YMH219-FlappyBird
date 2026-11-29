using FlappyBird.Core;

namespace FlappyBird.Tests;

public static class OyunTests
{
    private static Oyun YeniOyun(Zorluk? z = null) => new(800, 600, z ?? Zorluk.Normal, 0, new Random(42));

    [Test]
    public static void Baslangic_HazirDurumdaVeEnAzIkiEngelVar()
    {
        var o = YeniOyun();
        Assert.Equal(OyunDurumu.Hazir, o.Durum);
        Assert.True(o.Engeller.Count >= 2, "En az iki engel olmalı");
        Assert.Equal(0, o.Skor);
        Assert.True(o.Engeller.All(e => e.X > o.Kus.X), "Engeller kuşun sağında başlamalı");
    }

    [Test]
    public static void HazirDurumda_TickHicbirSeyiDegistirmez()
    {
        var o = YeniOyun();
        var y = o.Kus.Y;
        o.Tick();
        Assert.Equal(y, o.Kus.Y);
    }

    [Test]
    public static void YerCekimi_KusAsagiIner()
    {
        var o = YeniOyun();
        o.Zipla();                       // oyunu başlatır
        for (int i = 0; i < 30; i++) o.Tick();
        var y1 = o.Kus.Y;
        o.Tick();
        Assert.True(o.Kus.DikeyHiz > 0, "Bir süre sonra kuş düşmeli (pozitif hız)");
        Assert.True(o.Kus.Y > y1, "Kuşun Y'si artmalı (aşağı)");
    }

    [Test]
    public static void Zipla_KusuYukariHareketEttirir()
    {
        var o = YeniOyun();
        o.Zipla();
        var y0 = o.Kus.Y;
        o.Tick();
        Assert.True(o.Kus.Y < y0, "Zıpladıktan sonra kuş yukarı çıkmalı");
        Assert.Equal(OyunDurumu.Oynaniyor, o.Durum);
    }

    [Test]
    public static void Engeller_SagdanSolaHareketEder()
    {
        var o = YeniOyun();
        var x0 = o.Engeller.Select(e => e.X).ToArray();
        o.Zipla(); o.Tick();
        for (int i = 0; i < x0.Length; i++)
            Assert.True(o.Engeller[i].X < x0[i], "Engel sola kaymalı");
    }

    [Test]
    public static void EkranDisinaCikanEngel_SagaYenidenKonumlanir()
    {
        var o = YeniOyun(Zorluk.Kolay);
        o.Zipla();
        var ilk = o.Engeller[0];
        bool yenidenKonumlandi = false;
        float oncekiX = ilk.X;
        // Kuşu boşlukta tutarak oyunu sürdür (her karede boşluğun ortasına "ışınlamak" yerine yeterince zıpla)
        for (int i = 0; i < 2000 && o.Durum == OyunDurumu.Oynaniyor; i++)
        {
            BoslugaYonlendir(o);
            o.Tick();
            if (ilk.X > oncekiX + 100) { yenidenKonumlandi = true; break; }
            oncekiX = ilk.X;
        }
        Assert.True(yenidenKonumlandi, "Ekrandan çıkan engel sağ tarafa taşınmalı");
        Assert.True(ilk.X >= o.Genislik - o.Hiz, $"Yeniden konumlanan engel ekranın sağ kenarından girmeli (X={ilk.X})");
        Assert.True(!ilk.Gecildi, "Yeniden konumlanan engelin 'geçildi' bayrağı sıfırlanmalı");
    }

    [Test]
    public static void EngelGecilince_SkorBirKezArtar()
    {
        var o = YeniOyun(Zorluk.Kolay);
        int olay = 0;
        o.SkorArtti += (_, _) => olay++;
        o.Zipla();
        for (int i = 0; i < 3000 && o.Skor < 3 && o.Durum == OyunDurumu.Oynaniyor; i++)
        {
            BoslugaYonlendir(o);
            o.Tick();
        }
        Assert.Equal(OyunDurumu.Oynaniyor, o.Durum, $"Otomatik pilot çarpmamalıydı: {o.BitisNedeni}");
        Assert.Equal(3, o.Skor);
        Assert.Equal(3, olay);
        Assert.Equal(3, o.EnYuksekSkor);
    }

    [Test]
    public static void YereCarpinca_GameOver()
    {
        var o = YeniOyun();
        bool bitti = false;
        o.OyunBitti += (_, _) => bitti = true;
        o.Zipla();
        for (int i = 0; i < 500 && o.Durum == OyunDurumu.Oynaniyor; i++) o.Tick();
        Assert.Equal(OyunDurumu.Bitti, o.Durum);
        Assert.True(bitti, "OyunBitti olayı tetiklenmeli");
        Assert.Equal("Yere düştün!", o.BitisNedeni);
        var y = o.Kus.Y;
        o.Tick();
        Assert.Equal(y, o.Kus.Y, "Oyun bitince hareket durmalı");
        o.Zipla();
        Assert.Equal(OyunDurumu.Bitti, o.Durum, "Bitmiş oyunda zıplama oyunu başlatmamalı");
    }

    [Test]
    public static void EngeleCarpinca_GameOver()
    {
        var o = YeniOyun();
        o.Zipla();
        // Kuşu sürekli zıplatarak tavanda tut: üst boruya çarpar
        for (int i = 0; i < 2000 && o.Durum == OyunDurumu.Oynaniyor; i++)
        {
            if (i % 5 == 0) o.Zipla();
            o.Tick();
        }
        Assert.Equal(OyunDurumu.Bitti, o.Durum);
        Assert.Equal("Engele çarptın!", o.BitisNedeni);
    }

    [Test]
    public static void Sifirla_YeniOyunBaslatir()
    {
        var o = YeniOyun();
        o.Zipla();
        for (int i = 0; i < 500 && o.Durum == OyunDurumu.Oynaniyor; i++) o.Tick();
        o.Sifirla(Zorluk.Zor);
        Assert.Equal(OyunDurumu.Hazir, o.Durum);
        Assert.Equal(0, o.Skor);
        Assert.Equal(Zorluk.Zor, o.Zorluk);
        Assert.Equal(Zorluk.Zor.BaslangicHizi, o.Hiz);
        Assert.True(o.Engeller.All(e => e.X > o.Kus.X));
    }

    [Test]
    public static void Duraklat_OyunuDondururVeDevamEttirir()
    {
        var o = YeniOyun();
        o.Zipla(); o.Tick();
        o.DuraklatDevamEt();
        Assert.Equal(OyunDurumu.Duraklatildi, o.Durum);
        var y = o.Kus.Y;
        o.Tick();
        Assert.Equal(y, o.Kus.Y);
        o.DuraklatDevamEt();
        Assert.Equal(OyunDurumu.Oynaniyor, o.Durum);
    }

    [Test]
    public static void SeviyeIlerledikce_HizArtar()
    {
        var o = YeniOyun(Zorluk.Kolay);
        float baslangic = o.Hiz;
        int seviyeOlayi = 0;
        o.SeviyeAtladi += (_, _) => seviyeOlayi++;
        o.Zipla();
        for (int i = 0; i < 20000 && o.Skor < Oyun.SeviyeBasinaSkor && o.Durum == OyunDurumu.Oynaniyor; i++)
        {
            BoslugaYonlendir(o);
            o.Tick();
        }
        Assert.Equal(Oyun.SeviyeBasinaSkor, o.Skor, $"Skor {Oyun.SeviyeBasinaSkor} olmalı ({o.BitisNedeni})");
        Assert.Equal(2, o.Seviye);
        Assert.True(o.Hiz > baslangic, "Seviye 2'de hız artmalı");
        Assert.Equal(1, seviyeOlayi);
    }

    /// <summary>Basit otomatik pilot: kuş sonraki boşluğun ortasının altına düşünce zıplar.</summary>
    private static void BoslugaYonlendir(Oyun o)
    {
        var hedef = o.Engeller.Where(e => e.X + e.Genislik >= o.Kus.X).OrderBy(e => e.X).First();
        float hedefY = hedef.BoslukY + hedef.BoslukYuksekligi * 0.62f;
        if (o.Kus.Y + o.Kus.Yukseklik > hedefY && o.Kus.DikeyHiz > 0) o.Zipla();
    }
}

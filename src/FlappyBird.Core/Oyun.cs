namespace FlappyBird.Core;

/// <summary>
/// Oyun durumu (skor, hız, seviye, durum) ve oyun döngüsünün tek bir karesini yöneten sınıf.
/// Arayüzden bağımsızdır; Form yalnızca Tick() çağırır ve çizer.
/// </summary>
public class Oyun
{
    public const int EngelSayisi = 4;          // ekranda aynı anda en az iki engel bulunur (4 × 230 > ekran genişliği)
    public const float EngelAraligi = 230f;    // iki boru arasındaki yatay mesafe
    public const int SeviyeBasinaSkor = 5;     // her 5 puanda seviye ve hız artar
    public const float SeviyeHizArtisi = 0.4f;
    public const float MaksimumHiz = 8f;

    private readonly Random _rastgele;
    private readonly List<Engel> _engeller = new();

    public float Genislik { get; }
    public float Yukseklik { get; }
    public float ZeminY { get; }

    public Kus Kus { get; }
    public IReadOnlyList<Engel> Engeller => _engeller;
    public OyunDurumu Durum { get; private set; } = OyunDurumu.Hazir;
    public Zorluk Zorluk { get; private set; }

    public int Skor { get; private set; }
    public int EnYuksekSkor { get; private set; }
    public int Seviye => 1 + Skor / SeviyeBasinaSkor;
    public float Hiz => Math.Min(Zorluk.BaslangicHizi + (Seviye - 1) * SeviyeHizArtisi, MaksimumHiz);
    public long KareSayisi { get; private set; }
    public string? BitisNedeni { get; private set; }

    public event EventHandler? SkorArtti;
    public event EventHandler? OyunBitti;
    public event EventHandler? SeviyeAtladi;

    public Oyun(float genislik, float yukseklik, Zorluk? zorluk = null, int enYuksekSkor = 0, Random? rastgele = null)
    {
        if (genislik < 300 || yukseklik < 300) throw new ArgumentException("Oyun alanı çok küçük.");
        Genislik = genislik;
        Yukseklik = yukseklik;
        ZeminY = yukseklik - 70;
        Zorluk = zorluk ?? Zorluk.Normal;
        EnYuksekSkor = enYuksekSkor;
        _rastgele = rastgele ?? new Random();
        Kus = new Kus(genislik * 0.25f, ZeminY / 2);
        Sifirla();
    }

    /// <summary>Yeni oyun: skor, kuş ve engeller başlangıç durumuna döner.</summary>
    public void Sifirla(Zorluk? zorluk = null)
    {
        if (zorluk != null) Zorluk = zorluk;
        Skor = 0;
        KareSayisi = 0;
        BitisNedeni = null;
        Kus.Sifirla(ZeminY / 2 - Kus.Yukseklik / 2);
        _engeller.Clear();
        for (int i = 0; i < EngelSayisi; i++)
        {
            var e = new Engel(0, 0, Zorluk.BoslukYuksekligi, ZeminY) { Hiz = Hiz };
            e.YenidenKonumlandir(Genislik + 120 + i * EngelAraligi, RastgeleBoslukY(), Zorluk.BoslukYuksekligi);
            _engeller.Add(e);
        }
        Durum = OyunDurumu.Hazir;
    }

    /// <summary>Kuşu zıplatır. Hazır durumdaysa oyunu başlatır.</summary>
    public void Zipla()
    {
        if (Durum == OyunDurumu.Bitti || Durum == OyunDurumu.Duraklatildi) return;
        if (Durum == OyunDurumu.Hazir) Durum = OyunDurumu.Oynaniyor;
        Kus.Zipla();
    }

    public void DuraklatDevamEt()
    {
        if (Durum == OyunDurumu.Oynaniyor) Durum = OyunDurumu.Duraklatildi;
        else if (Durum == OyunDurumu.Duraklatildi) Durum = OyunDurumu.Oynaniyor;
    }

    /// <summary>Oyun döngüsünün bir karesi (Timer.Tick içinden çağrılır).</summary>
    public void Tick()
    {
        if (Durum != OyunDurumu.Oynaniyor) return;
        KareSayisi++;

        Kus.Guncelle();

        float enSagX = _engeller.Max(e => e.X);
        foreach (var e in _engeller)
        {
            e.Hiz = Hiz;
            e.Guncelle();

            // Ekran dışına çıkan engel en sağdaki engelin arkasına yeniden konumlandırılır
            if (e.EkranDisinda)
            {
                // Engel her zaman ekranın sağ kenarının dışından girer (ekranın ortasında "belirmez")
                float yeniX = Math.Max(enSagX + EngelAraligi, Genislik);
                e.YenidenKonumlandir(yeniX, RastgeleBoslukY(), Zorluk.BoslukYuksekligi);
                enSagX = e.X;
            }

            // Skor: kuş borunun sağ kenarını geçtiğinde bir kez artar
            if (!e.Gecildi && e.X + e.Genislik < Kus.X)
            {
                e.Gecildi = true;
                var eskiSeviye = Seviye;
                Skor++;
                if (Skor > EnYuksekSkor) EnYuksekSkor = Skor;
                SkorArtti?.Invoke(this, EventArgs.Empty);
                if (Seviye > eskiSeviye) SeviyeAtladi?.Invoke(this, EventArgs.Empty);
            }

            if (e.Carpisir(Kus.Sinirlar)) { Bitir("Engele çarptın!"); return; }
        }

        if (Kus.Y + Kus.Yukseklik >= ZeminY) { Bitir("Yere düştün!"); }
    }

    private void Bitir(string neden)
    {
        Durum = OyunDurumu.Bitti;
        BitisNedeni = neden;
        OyunBitti?.Invoke(this, EventArgs.Empty);
    }

    private float RastgeleBoslukY()
    {
        float min = 60, max = ZeminY - Zorluk.BoslukYuksekligi - 60;
        return (float)(min + _rastgele.NextDouble() * Math.Max(0, max - min));
    }
}

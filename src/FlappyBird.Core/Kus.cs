using System.Drawing;

namespace FlappyBird.Core;

/// <summary>Oyuncunun kontrol ettiği kuş: zıplar ve yer çekimiyle düşer.</summary>
public class Kus : OyunNesnesi
{
    public const float YerCekimi = 0.55f;      // her karede hıza eklenen ivme (piksel/kare²)
    public const float ZiplamaHizi = -8.5f;    // zıplama anındaki dikey hız (yukarı negatif)
    public const float MaksimumDusmeHizi = 12f;

    public float DikeyHiz { get; private set; }

    /// <summary>Çizimde kullanılan eğim açısı (derece): yükselirken yukarı, düşerken aşağı bakar.</summary>
    public float Aci => Math.Clamp(DikeyHiz * 4f, -30f, 70f);

    public Kus(float x, float y) : base(x, y, 34, 26) { }

    public void Zipla() => DikeyHiz = ZiplamaHizi;

    public override void Guncelle()
    {
        DikeyHiz = Math.Min(DikeyHiz + YerCekimi, MaksimumDusmeHizi);
        Y += DikeyHiz;
        if (Y < 0) { Y = 0; DikeyHiz = 0; } // tavanı geçemez
    }

    /// <summary>Çarpışma kutusu, görselden biraz küçük (daha adil oyun).</summary>
    public override RectangleF Sinirlar => new(X + 3, Y + 3, Genislik - 6, Yukseklik - 6);

    public void Sifirla(float y) { Y = y; DikeyHiz = 0; }
}

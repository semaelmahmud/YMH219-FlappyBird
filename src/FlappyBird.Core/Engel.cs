using System.Drawing;

namespace FlappyBird.Core;

/// <summary>
/// Bir boru çifti (üst + alt) ve aralarındaki geçiş boşluğu.
/// Sağdan sola hareket eder; ekran dışına çıkınca Oyun tarafından yeniden konumlandırılır.
/// </summary>
public class Engel : OyunNesnesi
{
    public const float BoruGenisligi = 64f;

    /// <summary>Boşluğun üst kenarının Y koordinatı.</summary>
    public float BoslukY { get; private set; }
    public float BoslukYuksekligi { get; private set; }
    private readonly float _zeminY;

    /// <summary>Kuş bu engeli geçtiğinde true olur (skor yalnızca bir kez artar).</summary>
    public bool Gecildi { get; set; }

    /// <summary>Mevcut yatay hız (piksel/kare). Oyun tarafından ayarlanır.</summary>
    public float Hiz { get; set; }

    public Engel(float x, float boslukY, float boslukYuksekligi, float zeminY)
        : base(x, 0, BoruGenisligi, zeminY)
    {
        BoslukY = boslukY;
        BoslukYuksekligi = boslukYuksekligi;
        _zeminY = zeminY;
    }

    public RectangleF UstBoru => new(X, 0, Genislik, BoslukY);
    public RectangleF AltBoru => new(X, BoslukY + BoslukYuksekligi, Genislik, _zeminY - (BoslukY + BoslukYuksekligi));

    public bool EkranDisinda => X + Genislik < 0;

    public override void Guncelle() => X -= Hiz;

    public void YenidenKonumlandir(float x, float boslukY, float boslukYuksekligi)
    {
        X = x;
        BoslukY = boslukY;
        BoslukYuksekligi = boslukYuksekligi;
        Gecildi = false;
    }

    public bool Carpisir(RectangleF r) => r.IntersectsWith(UstBoru) || r.IntersectsWith(AltBoru);
}

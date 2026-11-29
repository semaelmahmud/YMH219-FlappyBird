using System.Drawing;

namespace FlappyBird.Core;

/// <summary>Ekranda konumu ve boyutu olan tüm oyun nesnelerinin soyut temel sınıfı.</summary>
public abstract class OyunNesnesi
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Genislik { get; }
    public float Yukseklik { get; }

    protected OyunNesnesi(float x, float y, float genislik, float yukseklik)
    {
        X = x; Y = y; Genislik = genislik; Yukseklik = yukseklik;
    }

    /// <summary>Çarpışma kontrolü için sınır dikdörtgeni.</summary>
    public virtual RectangleF Sinirlar => new(X, Y, Genislik, Yukseklik);

    /// <summary>Her oyun karesinde nesnenin durumunu günceller.</summary>
    public abstract void Guncelle();
}

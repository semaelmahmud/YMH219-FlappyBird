namespace FlappyBird.Core;

public enum OyunDurumu { Hazir, Oynaniyor, Duraklatildi, Bitti }

/// <summary>Zorluk seviyesine göre başlangıç hızı ve boşluk yüksekliği.</summary>
public sealed record Zorluk(string Ad, float BaslangicHizi, float BoslukYuksekligi)
{
    public static readonly Zorluk Kolay = new("Kolay", 2.5f, 175f);
    public static readonly Zorluk Normal = new("Normal", 3.2f, 150f);
    public static readonly Zorluk Zor = new("Zor", 4.0f, 130f);
    public static IReadOnlyList<Zorluk> Tumu { get; } = new[] { Kolay, Normal, Zor };
    public override string ToString() => Ad;
}

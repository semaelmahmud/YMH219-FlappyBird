using FlappyBird.Core;

namespace FlappyBird.Tests;

public static class YuksekSkorTests
{
    [Test]
    public static void YazVeOku_AyniDegeriVerir()
    {
        var yol = Path.Combine(Path.GetTempPath(), "ymh219-flappy-test", Guid.NewGuid() + ".txt");
        var d = new YuksekSkorDeposu(yol);
        Assert.Equal(0, d.Oku(), "Dosya yokken 0");
        Assert.True(d.Yaz(17));
        Assert.Equal(17, new YuksekSkorDeposu(yol).Oku());
    }

    [Test]
    public static void BozukDosya_SifirDoner()
    {
        var yol = Path.Combine(Path.GetTempPath(), "ymh219-flappy-test", Guid.NewGuid() + ".txt");
        Directory.CreateDirectory(Path.GetDirectoryName(yol)!);
        File.WriteAllText(yol, "abc");
        Assert.Equal(0, new YuksekSkorDeposu(yol).Oku());
    }

    [Test]
    public static void OyunEnYuksekSkoruBaslangictaAlir()
    {
        var o = new Oyun(800, 600, Zorluk.Normal, enYuksekSkor: 25);
        Assert.Equal(25, o.EnYuksekSkor);
        o.Sifirla();
        Assert.Equal(25, o.EnYuksekSkor, "Yeni oyunda rekor korunmalı");
    }
}

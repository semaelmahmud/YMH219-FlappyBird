namespace FlappyBird.Core;

/// <summary>En yüksek skoru düz metin dosyasında saklar (İsteğe bağlı geliştirme).</summary>
public class YuksekSkorDeposu
{
    public string DosyaYolu { get; }

    public YuksekSkorDeposu(string dosyaYolu) => DosyaYolu = dosyaYolu;

    public static YuksekSkorDeposu Varsayilan() => new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-FlappyBird", "highscore.txt"));

    /// <summary>Dosya yoksa veya bozuksa 0 döner.</summary>
    public int Oku()
    {
        try
        {
            return File.Exists(DosyaYolu) && int.TryParse(File.ReadAllText(DosyaYolu).Trim(), out var s) && s >= 0 ? s : 0;
        }
        catch (IOException) { return 0; }
        catch (UnauthorizedAccessException) { return 0; }
    }

    /// <summary>Başarılıysa true; hata durumunda oyunu durdurmaz, false döner.</summary>
    public bool Yaz(int skor)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
            File.WriteAllText(DosyaYolu, skor.ToString());
            return true;
        }
        catch (IOException) { return false; }
        catch (UnauthorizedAccessException) { return false; }
    }
}

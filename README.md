# YMH219-FlappyBird — Flappy Bird Benzeri Masaüstü Oyunu

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi. Windows Forms üzerinde **Timer** ile oyun döngüsü ve **klavye olayları** kullanılarak geliştirilmiş Flappy Bird benzeri bir oyun. Görsel nesneler çalışma zamanında hareket ettirilir, çarpışma kontrolü yapılır ve oyun durumu nesne tabanlı bir yapı ile yönetilir.

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Dil ve çalışma zamanı |
| Windows Forms | Form, Panel (özel çizim), Timer, StatusStrip, ComboBox |
| GDI+ (`System.Drawing`) | Kuş, borular, zemin ve HUD çizimi (double-buffered) |
| `System.Media.SystemSounds` | Basit ses efektleri |
| Visual Studio 2026 | Geliştirme ortamı |

**NuGet paketi kullanılmamıştır.**

## Proje Yapısı ve Sınıf Tasarımı

```
YMH219-FlappyBird/
├── src/FlappyBird.Core/          # Oyun mantığı (arayüzden bağımsız, test edilebilir)
│   ├── OyunNesnesi.cs            # Soyut temel sınıf: X, Y, Genislik, Yukseklik, Sinirlar, Guncelle()
│   ├── Kus.cs                    # OyunNesnesi'nden türer: Zipla(), yer çekimi, dikey hız
│   ├── Engel.cs                  # OyunNesnesi'nden türer: üst/alt boru, boşluk, Carpisir(), YenidenKonumlandir()
│   ├── Oyun.cs                   # Oyun durumu: Skor, EnYuksekSkor, Seviye, Hiz, Durum + Tick() + olaylar
│   ├── Zorluk.cs                 # OyunDurumu enum + Zorluk (Kolay/Normal/Zor)
│   └── YuksekSkorDeposu.cs       # En yüksek skoru dosyada saklama
├── src/FlappyBird/               # Windows Forms arayüzü
│   ├── Forms/OyunForm.cs         # Timer, KeyDown, düğmeler, durum çubuğu
│   └── Forms/OyunPaneli.cs       # Titreşimsiz özel çizim paneli
└── tests/FlappyBird.Tests/       # 15 otomatik test
```

- **Kalıtım ve çok biçimlilik:** `Kus` ve `Engel`, soyut `OyunNesnesi` sınıfından türer ve `Guncelle()` / `Sinirlar` üyelerini kendine göre uygular.
- **Kapsülleme:** Skor, hız, seviye, durum gibi bilgiler `Oyun` sınıfının özellikleridir; dışarıdan yalnızca okunabilir.
- **Olaylar (event):** `SkorArtti`, `SeviyeAtladi`, `OyunBitti` — form bu olaylara abone olarak ses çalar ve durum çubuğunu günceller.

## Kurulum ve Çalıştırma

1. **.NET 10 SDK** ve **Visual Studio 2022 (17.14+) / 2026** (".NET masaüstü geliştirme" iş yükü).
2. `git clone https://github.com/semaelmahmud/YMH219-FlappyBird.git` → `YMH219-FlappyBird.sln` dosyasını açın.
3. Başlangıç projesi **FlappyBird** → **F5** / **Ctrl+F5**.
4. Komut satırı: `dotnet run --project src/FlappyBird`
5. Testler: `dotnet run --project tests/FlappyBird.Tests` (sonuç `test-results.txt` dosyasına da yazılır)

## Kontroller

| Tuş / Eylem | İşlev |
|---|---|
| **Boşluk**, **↑**, **W** veya fareyle tıklama | Zıpla (ilk basış oyunu başlatır) |
| **P** / **Esc** veya *Duraklat* düğmesi | Duraklat / Devam et |
| **Enter** / **R** veya *Yeni Oyun* düğmesi | Oyun bittikten sonra yeniden başlat |
| *Zorluk* kutusu | Kolay / Normal / Zor (hız ve boru aralığı değişir) |

## Temel Özellikler

- ✅ Kuş klavye ile yukarı hareket eder, **yer çekimi** ile aşağı iner (Timer + sabit zaman adımlı oyun döngüsü, saniyede 60 güncelleme)
- ✅ Aynı anda en az **iki engel** (toplam 4 boru çifti) sağdan sola hareket eder; ekran dışına çıkan engel ekranın sağ kenarından **yeniden konumlandırılır** (rastgele boşluk yüksekliği)
- ✅ Engele veya zemine çarpınca oyun durur ve **GAME OVER** bilgisi (neden + skor) gösterilir
- ✅ Engel başarıyla geçildikçe **skor artar** (her engel için bir kez)
- ✅ **Yeni Oyun / Yeniden Başlat** işlemi
- ✅ Hız, skor, seviye ve durum bilgileri sınıf özellikleri ile yönetilir ve durum çubuğunda gösterilir
- ⭐ İsteğe bağlı: **en yüksek skor dosyada saklanır** (`%AppData%\YMH219-FlappyBird\highscore.txt`), **seviye ilerledikçe hız artar** (her 5 puanda), **ses efektleri**, **üç zorluk seviyesi**, duraklatma, pencere odağı kaybedilince otomatik duraklatma

## Ekran Görüntüleri

**Oyun sırasında (duraklatılmış) — engeller, skor, durum çubuğu:**

![Oyun](docs/screenshots/01-oyun-duraklatildi.png)

**Game Over ekranı:**

![Game Over](docs/screenshots/02-game-over.png)

## Test Sonuçları

Bkz. [TEST_REPORT.md](TEST_REPORT.md) — 15/15 otomatik test geçti; oyun Windows üzerinde çalıştırılıp arayüzden test edildi.

## Bilinen Sınırlamalar / Geliştirme Notları

- Grafikler GDI+ ile kod içinde çizilir (harici resim dosyası yoktur).
- Ses efektleri Windows sistem seslerini kullanır.
- Pencere yeniden boyutlandırılabilir; oyun alanı oranı korunarak ölçeklenir.

## Öğrenci Bilgileri

- **Ad Soyad:** Sema Elmahmud
- **Öğrenci No:** 250541618
- **E-posta:** 250541618@firat.edu.tr
- **Ders:** Nesne Tabanlı Programlama (YMH 219)

## Yapay Zekâ Kullanımı

Bu projenin geliştirilmesinde yapay zekâ asistanı **Claude (Anthropic)** kullanılmıştır. Kodun büyük bölümü, README ve test raporu Claude yardımıyla hazırlanmıştır. Proje tarafımdan Windows üzerinde Visual Studio ile derlenmiş, çalıştırılmış ve test edilmiştir; test sonuçları ve ekran görüntüleri bu çalıştırmalardan alınmıştır.

# YMH219-FlappyBird — Test Raporu

**Ortam:** Windows 11 (NT 10.0.26300), Visual Studio 2026 Insiders, .NET SDK 11.0.100-rc.3, çalışma zamanı .NET 10.0.14
**Tarih:** 26.11.2026

## 1. Derleme

| Adım | Sonuç |
|---|---|
| İlk derleme | ❌ 1 hata: `WFO1000` — `OyunPaneli.Oyun` özelliği için tasarımcı serileştirme ayarı yok |
| Düzeltme: `[Browsable(false)]`, `[DesignerSerializationVisibility(Hidden)]` | ✅ 3 başarılı, 0 başarısız |

## 2. Otomatik Testler — 15/15 GEÇTİ

```
[GEÇTİ]  OyunTests.Baslangic_HazirDurumdaVeEnAzIkiEngelVar
[GEÇTİ]  OyunTests.HazirDurumda_TickHicbirSeyiDegistirmez
[GEÇTİ]  OyunTests.YerCekimi_KusAsagiIner
[GEÇTİ]  OyunTests.Zipla_KusuYukariHareketEttirir
[GEÇTİ]  OyunTests.Engeller_SagdanSolaHareketEder
[GEÇTİ]  OyunTests.EkranDisinaCikanEngel_SagaYenidenKonumlanir
[GEÇTİ]  OyunTests.EngelGecilince_SkorBirKezArtar
[GEÇTİ]  OyunTests.YereCarpinca_GameOver
[GEÇTİ]  OyunTests.EngeleCarpinca_GameOver
[GEÇTİ]  OyunTests.Sifirla_YeniOyunBaslatir
[GEÇTİ]  OyunTests.Duraklat_OyunuDondururVeDevamEttirir
[GEÇTİ]  OyunTests.SeviyeIlerledikce_HizArtar
[GEÇTİ]  YuksekSkorTests.YazVeOku_AyniDegeriVerir
[GEÇTİ]  YuksekSkorTests.BozukDosya_SifirDoner
[GEÇTİ]  YuksekSkorTests.OyunEnYuksekSkoruBaslangictaAlir
Toplam: 15, Geçen: 15, Kalan: 0
```

Skor/seviye testleri, kuşu boru boşluğuna yönlendiren basit bir "otomatik pilot" ile gerçek oyun döngüsünü (Tick) çalıştırarak yapılır.

## 3. Arayüz (Elle) Testleri — Windows üzerinde

| # | Senaryo | Sonuç |
|---|---|---|
| 1 | Açılış: "Hazır!" ekranı, kuş, bulutlar, durum çubuğu (Skor/En yüksek/Seviye/Hız/Durum) | ✅ |
| 2 | Boşluk / ↑ / W / fare tıklaması ile zıplama ve oyunu başlatma | ✅ |
| 3 | Yer çekimi: tuşa basılmayınca kuş düşer | ✅ |
| 4 | Borular sağdan sola hareket eder, aynı anda birden fazla boru görünür | ✅ |
| 5 | Zemine çarpma → "GAME OVER — Yere düştün!" | ✅ |
| 6 | Boruya çarpma → "GAME OVER — Engele çarptın!" | ✅ |
| 7 | Enter ile yeniden başlatma | ✅ |
| 8 | "Yeni Oyun / Yeniden Başlat" düğmesi | ✅ |
| 9 | Duraklat düğmesi → "DURAKLATILDI", düğme "Devam (P)" olur; Devam ile oyun sürer | ✅ |
| 10 | Zorluk "Zor" seçilince hız 4.0, "Kolay" seçilince 2.5 olur | ✅ |

## 4. Bulunan ve Düzeltilen Hatalar

1. **Boru ekranın ortasında beliriyordu** (otomatik test yakaladı): 3 boru × 230 px aralık < ekran genişliği olduğundan, ekrandan çıkan boru x≈626'ya taşınıyordu. → Boru sayısı 4 yapıldı ve yeniden konumlandırmada `Math.Max(enSagX + aralık, ekranGenişliği)` kullanıldı.
2. **HUD yazıları bozuk/yanlış boyutta çiziliyordu** (%150 DPI ekranda): punto cinsinden fontlar ölçek dönüşümüyle bozuluyordu. → Fontlar `GraphicsUnit.Pixel` ile oyun koordinatlarında tanımlandı; oyun alanı orantılı (bozulmasız) ölçeklenip ortalandı.
3. **Oyun yarı hızda çalışıyordu:** WinForms Timer'ın ~15,6 ms çözünürlüğü nedeniyle 16 ms aralık ≈ 31 ms oluyordu. → Stopwatch tabanlı sabit zaman adımlı döngü (saniyede 60 güncelleme) eklendi.
4. **Zorluk kutusu kullanıldıktan sonra klavye çalışmıyordu:** `ActiveControl = null` pencereyi odaksız bırakıyordu. → Oyun paneli odak alabilir yapıldı (`Selectable`, `IsInputKey`) ve düğme/kutu kullanımından sonra odak panele verildi.

## 5. Test Edilemeyenler / Notlar

- **Uzaktan kumanda gecikmesi nedeniyle canlı oyunda boru geçip skor kazanma elle gösterilemedi:** Test sırasında tuş basışları uzaktan (Computer Use) gönderildi ve her tuş ~1 sn, her tıklama ~0,3 sn gecikmeli ulaştı; bu hızla kuşu boşluktan geçirmek mümkün olmadı. Skorun artması, seviye/hız artışı ve en yüksek skorun güncellenmesi **otomatik testlerle** (gerçek `Tick()` döngüsü ile 3 ve 5 boru geçilerek) doğrulandı. Gerçek klavyeyle oynanışın kontrol edilmesi önerilir.
- En yüksek skorun dosyaya yazılması otomatik testle doğrulandı; arayüzde rekor 0 kaldığı için dosya yazımı arayüzden tetiklenmedi.
- Ses efektlerinin duyulup duyulmadığı (hoparlör) kontrol edilemedi; kod `SystemSounds` çağırır.

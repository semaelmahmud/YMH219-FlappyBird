using System.Diagnostics;
using System.Media;
using FlappyBird.Core;

namespace FlappyBird.Forms;

/// <summary>
/// Ana oyun penceresi: Timer ile oyun döngüsünü çalıştırır, klavye olaylarını Oyun nesnesine iletir,
/// durum çubuğunda skor/hız/seviye bilgilerini gösterir.
/// </summary>
public partial class OyunForm : Form
{
    private readonly YuksekSkorDeposu _skorDeposu = YuksekSkorDeposu.Varsayilan();
    private readonly Oyun _oyun;

    // Sabit zaman adımlı döngü: Timer'ın çözünürlüğü (~15,6 ms) ne olursa olsun oyun saniyede 60 güncelleme yapar.
    private const double AdimMs = 1000.0 / 60.0;
    private readonly Stopwatch _saat = Stopwatch.StartNew();
    private double _sonZaman;
    private double _birikenMs;

    public OyunForm()
    {
        InitializeComponent();
        cmbZorluk.Items.AddRange(Zorluk.Tumu.Cast<object>().ToArray());
        cmbZorluk.SelectedItem = Zorluk.Normal;

        _oyun = new Oyun(800, 600, Zorluk.Normal, _skorDeposu.Oku());
        _oyun.SkorArtti += (_, _) => { if (chkSes.Checked) SystemSounds.Asterisk.Play(); };
        _oyun.SeviyeAtladi += (_, _) => DurumYaz($"Seviye {_oyun.Seviye}! Hız arttı: {_oyun.Hiz:0.0}");
        _oyun.OyunBitti += Oyun_OyunBitti;
        oyunPaneli.Oyun = _oyun;
        BilgileriGuncelle();
        Shown += (_, _) => oyunPaneli.Focus();
    }

    // ------------------------------------------------------------ Oyun döngüsü
    private void oyunTimer_Tick(object? sender, EventArgs e)
    {
        double simdi = _saat.Elapsed.TotalMilliseconds;
        _birikenMs += Math.Min(simdi - _sonZaman, 100); // uzun takılmalarda "ışınlanmayı" önle
        _sonZaman = simdi;

        while (_birikenMs >= AdimMs)
        {
            _oyun.Tick();
            _birikenMs -= AdimMs;
        }
        oyunPaneli.Invalidate();
        BilgileriGuncelle();
    }

    private void Oyun_OyunBitti(object? sender, EventArgs e)
    {
        if (chkSes.Checked) SystemSounds.Hand.Play();
        bool rekor = _oyun.Skor > 0 && _oyun.Skor >= _oyun.EnYuksekSkor;
        bool kaydedildi = !rekor || _skorDeposu.Yaz(_oyun.EnYuksekSkor);
        DurumYaz(!kaydedildi ? "Uyarı: En yüksek skor dosyaya kaydedilemedi."
               : rekor ? $"Game Over — YENİ REKOR: {_oyun.Skor}!"
               : $"Game Over — {_oyun.BitisNedeni} Skor: {_oyun.Skor}");
        btnDuraklat.Enabled = false;
    }

    private void BilgileriGuncelle()
    {
        lblSkor.Text = $"Skor: {_oyun.Skor}";
        lblEnYuksek.Text = $"En yüksek: {_oyun.EnYuksekSkor}";
        lblSeviye.Text = $"Seviye: {_oyun.Seviye}";
        lblHiz.Text = $"Hız: {_oyun.Hiz:0.0}";
        lblDurum.Text = _oyun.Durum switch
        {
            OyunDurumu.Hazir => "Durum: Hazır",
            OyunDurumu.Oynaniyor => "Durum: Oynanıyor",
            OyunDurumu.Duraklatildi => "Durum: Duraklatıldı",
            _ => "Durum: GAME OVER"
        };
        lblDurum.ForeColor = _oyun.Durum == OyunDurumu.Bitti ? Color.Firebrick : SystemColors.ControlText;
        btnDuraklat.Text = _oyun.Durum == OyunDurumu.Duraklatildi ? "Devam (P)" : "Duraklat (P)";
        btnDuraklat.Enabled = _oyun.Durum is OyunDurumu.Oynaniyor or OyunDurumu.Duraklatildi;
        cmbZorluk.Enabled = _oyun.Durum is OyunDurumu.Hazir or OyunDurumu.Bitti;
    }

    // ------------------------------------------------------------ Klavye
    /// <summary>
    /// Form.KeyPreview = true olduğundan tuşlar önce formun KeyDown olayına gelir.
    /// Boşluk / Yukarı ok / W: zıpla — P / Esc: duraklat — Enter / R: oyun bittiyse yeniden başlat.
    /// </summary>
    private void OyunForm_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
            case Keys.Up:
            case Keys.W:
                _oyun.Zipla();
                break;
            case Keys.P:
            case Keys.Escape:
                Duraklat();
                break;
            case Keys.Enter:
            case Keys.R:
                if (_oyun.Durum == OyunDurumu.Bitti) YeniOyun();
                break;
            default:
                return;
        }
        e.Handled = true;
        e.SuppressKeyPress = true; // tuşun başka bir kontrole (ör. düğmeye) gitmesini engelle
    }

    /// <summary>
    /// Yön tuşları, Enter ve Esc normalde "diyalog tuşu" olarak işlenip KeyDown olayına ulaşmaz.
    /// Oyun tuşlarını diyalog tuşu saymayarak KeyDown'a gitmelerini sağlarız.
    /// </summary>
    protected override bool ProcessDialogKey(Keys keyData)
    {
        if (keyData is Keys.Up or Keys.Enter or Keys.Escape or Keys.Space) return false;
        return base.ProcessDialogKey(keyData);
    }

    /// <summary>
    /// Düğme/kutu kullanıldıktan sonra klavye odağını oyun paneline verir; böylece Boşluk tuşu düğmeye basmaz
    /// ve yön tuşları ComboBox seçimini değiştirmez. BeginInvoke: açılır liste kapandıktan sonra çalışsın.
    /// </summary>
    private void OdagiBirak() => BeginInvoke(() => oyunPaneli.Focus());

    private void oyunPaneli_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) _oyun.Zipla();
    }

    // ------------------------------------------------------------ Komutlar
    private void btnYeniOyun_Click(object? sender, EventArgs e) { YeniOyun(); OdagiBirak(); }
    private void btnDuraklat_Click(object? sender, EventArgs e) { Duraklat(); OdagiBirak(); }
    private void chkSes_CheckedChanged(object? sender, EventArgs e) => OdagiBirak();

    private void YeniOyun()
    {
        _oyun.Sifirla(cmbZorluk.SelectedItem as Zorluk);
        DurumYaz($"Yeni oyun ({_oyun.Zorluk.Ad}). Başlamak için Boşluk tuşuna basın.");
        oyunPaneli.Invalidate();
        BilgileriGuncelle();
    }

    private void Duraklat()
    {
        _oyun.DuraklatDevamEt();
        BilgileriGuncelle();
        oyunPaneli.Invalidate();
    }

    private void cmbZorluk_SelectionChangeCommitted(object? sender, EventArgs e) { YeniOyun(); OdagiBirak(); }

    private void OyunForm_Deactivate(object? sender, EventArgs e)
    {
        // Pencere odağı kaybedince oyunu otomatik duraklat
        if (_oyun.Durum == OyunDurumu.Oynaniyor) Duraklat();
    }

    private void OyunForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        oyunTimer.Stop();
        if (_oyun.EnYuksekSkor > 0) _skorDeposu.Yaz(_oyun.EnYuksekSkor);
    }

    private void DurumYaz(string s) => lblMesaj.Text = s;
}

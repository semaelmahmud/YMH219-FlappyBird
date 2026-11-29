using System.ComponentModel;
using System.Drawing.Drawing2D;
using FlappyBird.Core;

namespace FlappyBird.Forms;

/// <summary>
/// Oyun alanını çizen, titreşimsiz (double-buffered) panel.
/// Oyun mantığına dokunmaz; yalnızca Oyun nesnesinin durumunu görselleştirir.
/// </summary>
public class OyunPaneli : Panel
{
    private static readonly Color GokUst = Color.FromArgb(78, 192, 202);
    private static readonly Color GokAlt = Color.FromArgb(180, 232, 236);
    private static readonly Color BoruRenk = Color.FromArgb(94, 182, 60);
    private static readonly Color BoruKenar = Color.FromArgb(52, 110, 30);
    private static readonly Color ZeminRenk = Color.FromArgb(222, 216, 149);
    private static readonly Color CimRenk = Color.FromArgb(120, 200, 80);

    /// <summary>Çizilecek oyun. Tasarımcı tarafından serileştirilmez (çalışma zamanında atanır).</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Oyun? Oyun { get; set; }

    public OyunPaneli()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.Selectable, true); // klavye odağını alabilsin (oyun tuşları buraya gelir)
        TabStop = true;
    }

    /// <summary>Oyun tuşları "diyalog tuşu" (odak değiştirme vb.) sayılmasın; KeyDown olayına ulaşsın.</summary>
    protected override bool IsInputKey(Keys keyData) =>
        keyData is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.Space or Keys.Enter or Keys.Escape
        || base.IsInputKey(keyData);

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Focus();
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        if (Oyun is null) return;

        // Oyun koordinatlarını (800x600) panel boyutuna orantılı ölçekle ve ortala (bozulmasız görüntü)
        g.Clear(Color.FromArgb(30, 30, 30));
        float olcek = Math.Min(Width / Oyun.Genislik, Height / Oyun.Yukseklik);
        g.TranslateTransform((Width - Oyun.Genislik * olcek) / 2f, (Height - Oyun.Yukseklik * olcek) / 2f);
        g.ScaleTransform(olcek, olcek);
        g.SetClip(new RectangleF(0, 0, Oyun.Genislik, Oyun.Yukseklik));

        using (var gok = new LinearGradientBrush(new RectangleF(0, 0, Oyun.Genislik, Oyun.ZeminY), GokUst, GokAlt, 90f))
            g.FillRectangle(gok, 0, 0, Oyun.Genislik, Oyun.ZeminY);

        BulutlariCiz(g);

        foreach (var en in Oyun.Engeller)
        {
            BoruCiz(g, en.UstBoru, ustBoru: true);
            BoruCiz(g, en.AltBoru, ustBoru: false);
        }

        // Zemin
        using (var zb = new SolidBrush(ZeminRenk)) g.FillRectangle(zb, 0, Oyun.ZeminY, Oyun.Genislik, Oyun.Yukseklik - Oyun.ZeminY);
        using (var cb = new SolidBrush(CimRenk)) g.FillRectangle(cb, 0, Oyun.ZeminY, Oyun.Genislik, 12);
        float kayma = (Oyun.KareSayisi * Oyun.Hiz) % 24;
        using (var cizgi = new Pen(Color.FromArgb(90, 160, 60), 2))
            for (float x = -kayma; x < Oyun.Genislik; x += 24) g.DrawLine(cizgi, x, Oyun.ZeminY + 12, x + 12, Oyun.ZeminY);

        KusCiz(g, Oyun.Kus);
        HudCiz(g);
    }

    private void BulutlariCiz(Graphics g)
    {
        using var b = new SolidBrush(Color.FromArgb(200, 255, 255, 255));
        float kayma = (Oyun!.KareSayisi * 0.5f) % (Oyun.Genislik + 200);
        foreach (var (x, y, s) in new[] { (100f, 80f, 1f), (420f, 140f, 0.8f), (700f, 60f, 1.2f) })
        {
            float bx = (x - kayma + Oyun.Genislik + 200) % (Oyun.Genislik + 200) - 100;
            g.FillEllipse(b, bx, y, 70 * s, 30 * s);
            g.FillEllipse(b, bx + 25 * s, y - 15 * s, 60 * s, 40 * s);
            g.FillEllipse(b, bx + 55 * s, y, 60 * s, 30 * s);
        }
    }

    private static void BoruCiz(Graphics g, RectangleF r, bool ustBoru)
    {
        if (r.Height <= 0) return;
        using var firca = new LinearGradientBrush(new RectangleF(r.X, 0, r.Width, 10), BoruRenk, Color.FromArgb(140, 220, 100), 0f);
        using var kalem = new Pen(BoruKenar, 3);
        g.FillRectangle(firca, r);
        g.DrawRectangle(kalem, r.X, r.Y, r.Width, r.Height);
        // Boru ağzı
        var agiz = ustBoru
            ? new RectangleF(r.X - 5, r.Bottom - 26, r.Width + 10, 26)
            : new RectangleF(r.X - 5, r.Y, r.Width + 10, 26);
        g.FillRectangle(firca, agiz);
        g.DrawRectangle(kalem, agiz.X, agiz.Y, agiz.Width, agiz.Height);
    }

    private static void KusCiz(Graphics g, Kus k)
    {
        var durum = g.Save();
        g.TranslateTransform(k.X + k.Genislik / 2, k.Y + k.Yukseklik / 2);
        g.RotateTransform(k.Aci);
        float w = k.Genislik, h = k.Yukseklik;
        using (var govde = new SolidBrush(Color.FromArgb(250, 204, 21))) g.FillEllipse(govde, -w / 2, -h / 2, w, h);
        using (var kenar = new Pen(Color.FromArgb(120, 80, 0), 2)) g.DrawEllipse(kenar, -w / 2, -h / 2, w, h);
        using (var kanat = new SolidBrush(Color.FromArgb(255, 240, 160))) g.FillEllipse(kanat, -w / 2 + 2, -2, w / 2, h / 2.4f);
        g.FillEllipse(Brushes.White, w / 2 - 14, -h / 2 + 3, 11, 11);
        g.FillEllipse(Brushes.Black, w / 2 - 8, -h / 2 + 6, 4, 5);
        using (var gaga = new SolidBrush(Color.FromArgb(240, 100, 40)))
            g.FillPolygon(gaga, new[] { new PointF(w / 2 - 3, 0), new PointF(w / 2 + 10, 3), new PointF(w / 2 - 3, 7) });
        g.Restore(durum);
    }

    private void HudCiz(Graphics g)
    {
        var o = Oyun!;
        using var skorFont = new Font("Segoe UI", 56, FontStyle.Bold, GraphicsUnit.Pixel);
        using var orta = new StringFormat { Alignment = StringAlignment.Center };
        GolgeliYazi(g, o.Skor.ToString(), skorFont, new RectangleF(0, 20, o.Genislik, 70), orta);

        using var buyuk = new Font("Segoe UI", 44, FontStyle.Bold, GraphicsUnit.Pixel);
        using var kucuk = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel);
        if (o.Durum == OyunDurumu.Hazir)
        {
            GolgeliYazi(g, "Hazır!", buyuk, new RectangleF(0, o.ZeminY / 2 - 110, o.Genislik, 60), orta);
            GolgeliYazi(g, "Başlamak ve zıplamak için BOŞLUK / YUKARI OK veya fareyle tıkla", kucuk,
                new RectangleF(0, o.ZeminY / 2 + 50, o.Genislik, 30), orta);
        }
        else if (o.Durum == OyunDurumu.Duraklatildi)
        {
            GolgeliYazi(g, "DURAKLATILDI", buyuk, new RectangleF(0, o.ZeminY / 2 - 60, o.Genislik, 60), orta);
            GolgeliYazi(g, "Devam etmek için P", kucuk, new RectangleF(0, o.ZeminY / 2 + 5, o.Genislik, 30), orta);
        }
        else if (o.Durum == OyunDurumu.Bitti)
        {
            using var panel = new SolidBrush(Color.FromArgb(215, 255, 248, 225));
            var kutu = new RectangleF(o.Genislik / 2 - 190, o.ZeminY / 2 - 120, 380, 220);
            g.FillRectangle(panel, kutu);
            using (var kenar = new Pen(Color.FromArgb(160, 100, 40), 4)) g.DrawRectangle(kenar, kutu.X, kutu.Y, kutu.Width, kutu.Height);
            using var kirmizi = new SolidBrush(Color.FromArgb(220, 60, 40));
            using var koyu = new SolidBrush(Color.FromArgb(70, 50, 30));
            g.DrawString("GAME OVER", buyuk, kirmizi, new RectangleF(kutu.X, kutu.Y + 10, kutu.Width, 60), orta);
            g.DrawString(o.BitisNedeni ?? "", kucuk, koyu, new RectangleF(kutu.X, kutu.Y + 72, kutu.Width, 26), orta);
            g.DrawString($"Skor: {o.Skor}    En yüksek: {o.EnYuksekSkor}", kucuk, koyu, new RectangleF(kutu.X, kutu.Y + 110, kutu.Width, 26), orta);
            g.DrawString("Yeniden başlamak için ENTER / R veya 'Yeni Oyun'", kucuk, koyu, new RectangleF(kutu.X, kutu.Y + 160, kutu.Width, 50), orta);
        }
    }

    private static void GolgeliYazi(Graphics g, string s, Font f, RectangleF r, StringFormat sf)
    {
        using var golge = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
        g.DrawString(s, f, golge, new RectangleF(r.X + 3, r.Y + 3, r.Width, r.Height), sf);
        g.DrawString(s, f, Brushes.White, r, sf);
    }
}

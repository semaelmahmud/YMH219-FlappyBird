#nullable disable
namespace FlappyBird.Forms;

partial class OyunForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        oyunTimer = new System.Windows.Forms.Timer(components);
        pnlUst = new FlowLayoutPanel();
        btnYeniOyun = new Button();
        btnDuraklat = new Button();
        lblZorluk = new Label();
        cmbZorluk = new ComboBox();
        chkSes = new CheckBox();
        lblYardim = new Label();
        oyunPaneli = new OyunPaneli();
        statusStrip = new StatusStrip();
        lblSkor = new ToolStripStatusLabel();
        lblEnYuksek = new ToolStripStatusLabel();
        lblSeviye = new ToolStripStatusLabel();
        lblHiz = new ToolStripStatusLabel();
        lblDurum = new ToolStripStatusLabel();
        lblMesaj = new ToolStripStatusLabel();
        pnlUst.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // oyunTimer — ~60 FPS oyun döngüsü
        //
        oyunTimer.Enabled = true;
        oyunTimer.Interval = 10;
        oyunTimer.Tick += oyunTimer_Tick;
        //
        // pnlUst
        //
        pnlUst.AutoSize = true;
        pnlUst.Controls.Add(btnYeniOyun);
        pnlUst.Controls.Add(btnDuraklat);
        pnlUst.Controls.Add(lblZorluk);
        pnlUst.Controls.Add(cmbZorluk);
        pnlUst.Controls.Add(chkSes);
        pnlUst.Controls.Add(lblYardim);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(4);
        btnYeniOyun.AutoSize = true;
        btnYeniOyun.Name = "btnYeniOyun";
        btnYeniOyun.Size = new Size(140, 30);
        btnYeniOyun.Text = "Yeni Oyun / Yeniden Başlat";
        btnYeniOyun.TabStop = false;
        btnYeniOyun.Click += btnYeniOyun_Click;
        btnDuraklat.AutoSize = true;
        btnDuraklat.Name = "btnDuraklat";
        btnDuraklat.Size = new Size(110, 30);
        btnDuraklat.Text = "Duraklat (P)";
        btnDuraklat.TabStop = false;
        btnDuraklat.Click += btnDuraklat_Click;
        lblZorluk.Anchor = AnchorStyles.Left;
        lblZorluk.AutoSize = true;
        lblZorluk.Margin = new Padding(12, 0, 3, 0);
        lblZorluk.Name = "lblZorluk";
        lblZorluk.Text = "Zorluk:";
        cmbZorluk.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbZorluk.Name = "cmbZorluk";
        cmbZorluk.Size = new Size(100, 28);
        cmbZorluk.TabStop = false;
        cmbZorluk.SelectionChangeCommitted += cmbZorluk_SelectionChangeCommitted;
        chkSes.Anchor = AnchorStyles.Left;
        chkSes.AutoSize = true;
        chkSes.Checked = true;
        chkSes.Margin = new Padding(12, 3, 3, 3);
        chkSes.Name = "chkSes";
        chkSes.TabStop = false;
        chkSes.Text = "Ses efektleri";
        chkSes.CheckedChanged += chkSes_CheckedChanged;
        lblYardim.Anchor = AnchorStyles.Left;
        lblYardim.AutoSize = true;
        lblYardim.ForeColor = SystemColors.GrayText;
        lblYardim.Margin = new Padding(12, 0, 3, 0);
        lblYardim.Name = "lblYardim";
        lblYardim.Text = "Boşluk/↑: zıpla   P: duraklat   Enter/R: yeniden başlat";
        //
        // oyunPaneli
        //
        oyunPaneli.Dock = DockStyle.Fill;
        oyunPaneli.Name = "oyunPaneli";
        oyunPaneli.MouseDown += oyunPaneli_MouseDown;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblSkor, lblEnYuksek, lblSeviye, lblHiz, lblDurum, lblMesaj });
        statusStrip.Name = "statusStrip";
        lblSkor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSkor.Name = "lblSkor";
        lblSkor.Text = "Skor: 0";
        lblEnYuksek.Name = "lblEnYuksek";
        lblEnYuksek.Text = "En yüksek: 0";
        lblSeviye.Name = "lblSeviye";
        lblSeviye.Text = "Seviye: 1";
        lblHiz.Name = "lblHiz";
        lblHiz.Text = "Hız: 0";
        lblDurum.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDurum.Name = "lblDurum";
        lblDurum.Text = "Durum: Hazır";
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Spring = true;
        lblMesaj.Text = "Başlamak için Boşluk tuşuna basın.";
        lblMesaj.TextAlign = ContentAlignment.MiddleRight;
        //
        // OyunForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 668);
        Controls.Add(oyunPaneli);
        Controls.Add(statusStrip);
        Controls.Add(pnlUst);
        Font = new Font("Segoe UI", 9F);
        KeyPreview = true;
        MinimumSize = new Size(640, 560);
        Name = "OyunForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Flappy Bird";
        Deactivate += OyunForm_Deactivate;
        FormClosing += OyunForm_FormClosing;
        KeyDown += OyunForm_KeyDown;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Timer oyunTimer;
    private FlowLayoutPanel pnlUst;
    private Button btnYeniOyun;
    private Button btnDuraklat;
    private Label lblZorluk;
    private ComboBox cmbZorluk;
    private CheckBox chkSes;
    private Label lblYardim;
    private OyunPaneli oyunPaneli;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblSkor;
    private ToolStripStatusLabel lblEnYuksek;
    private ToolStripStatusLabel lblSeviye;
    private ToolStripStatusLabel lblHiz;
    private ToolStripStatusLabel lblDurum;
    private ToolStripStatusLabel lblMesaj;
}

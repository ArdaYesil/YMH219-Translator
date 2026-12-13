namespace Translator;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _ceviriServisi.Dispose();
            _sesliOkuma.Dispose();
            _iptalKaynagi?.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlDurum = new Panel();
        lblDurum = new Label();
        prgIstek = new ProgressBar();
        tblAna = new TableLayoutPanel();
        pnlDiller = new FlowLayoutPanel();
        lblKaynakDil = new Label();
        cmbKaynakDil = new ComboBox();
        btnDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedefDil = new ComboBox();
        tblMetinler = new TableLayoutPanel();
        grpKaynak = new GroupBox();
        txtKaynak = new TextBox();
        lblKarakter = new Label();
        grpSonuc = new GroupBox();
        txtSonuc = new TextBox();
        lblSonucBilgi = new Label();
        pnlDugmeler = new FlowLayoutPanel();
        btnCevir = new Button();
        btnIptal = new Button();
        btnTemizle = new Button();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        grpGecmis = new GroupBox();
        lvGecmis = new ListView();
        colSaat = new ColumnHeader();
        colDiller = new ColumnHeader();
        colKaynak = new ColumnHeader();
        colCeviri = new ColumnHeader();
        pnlGecmisDugmeler = new FlowLayoutPanel();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        lblGecmisBilgi = new Label();
        toolTip = new ToolTip(components);

        pnlDurum.Name = "pnlDurum";
        lblDurum.Name = "lblDurum";
        prgIstek.Name = "prgIstek";
        tblAna.Name = "tblAna";
        pnlDiller.Name = "pnlDiller";
        lblKaynakDil.Name = "lblKaynakDil";
        cmbKaynakDil.Name = "cmbKaynakDil";
        btnDegistir.Name = "btnDegistir";
        lblHedefDil.Name = "lblHedefDil";
        cmbHedefDil.Name = "cmbHedefDil";
        tblMetinler.Name = "tblMetinler";
        grpKaynak.Name = "grpKaynak";
        txtKaynak.Name = "txtKaynak";
        lblKarakter.Name = "lblKarakter";
        grpSonuc.Name = "grpSonuc";
        txtSonuc.Name = "txtSonuc";
        lblSonucBilgi.Name = "lblSonucBilgi";
        pnlDugmeler.Name = "pnlDugmeler";
        btnCevir.Name = "btnCevir";
        btnIptal.Name = "btnIptal";
        btnTemizle.Name = "btnTemizle";
        btnKopyala.Name = "btnKopyala";
        btnSesliOku.Name = "btnSesliOku";
        grpGecmis.Name = "grpGecmis";
        lvGecmis.Name = "lvGecmis";
        pnlGecmisDugmeler.Name = "pnlGecmisDugmeler";
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        lblGecmisBilgi.Name = "lblGecmisBilgi";

        pnlDurum.SuspendLayout();
        tblAna.SuspendLayout();
        pnlDiller.SuspendLayout();
        tblMetinler.SuspendLayout();
        grpKaynak.SuspendLayout();
        grpSonuc.SuspendLayout();
        pnlDugmeler.SuspendLayout();
        grpGecmis.SuspendLayout();
        pnlGecmisDugmeler.SuspendLayout();
        SuspendLayout();

        // ---------------- Durum çubuğu (üstte, renkli) ----------------
        pnlDurum.BackColor = Color.FromArgb(52, 73, 94);
        pnlDurum.Controls.Add(lblDurum);
        pnlDurum.Controls.Add(prgIstek);
        pnlDurum.Dock = DockStyle.Top;
        pnlDurum.Height = 40;
        pnlDurum.Padding = new Padding(14, 0, 14, 0);

        lblDurum.Dock = DockStyle.Fill;
        lblDurum.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
        lblDurum.ForeColor = Color.White;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;

        prgIstek.Dock = DockStyle.Right;
        prgIstek.Width = 160;
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.MarqueeAnimationSpeed = 25;
        prgIstek.Visible = false;

        // ---------------- Ana düzen ----------------
        tblAna.ColumnCount = 1;
        tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tblAna.RowCount = 4;
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        tblAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        tblAna.Controls.Add(pnlDiller, 0, 0);
        tblAna.Controls.Add(tblMetinler, 0, 1);
        tblAna.Controls.Add(pnlDugmeler, 0, 2);
        tblAna.Controls.Add(grpGecmis, 0, 3);
        tblAna.Dock = DockStyle.Fill;
        tblAna.Padding = new Padding(10, 8, 10, 10);

        // ---------------- Dil seçimi ----------------
        pnlDiller.AutoSize = true;
        pnlDiller.Dock = DockStyle.Fill;
        pnlDiller.WrapContents = false;
        pnlDiller.Controls.Add(lblKaynakDil);
        pnlDiller.Controls.Add(cmbKaynakDil);
        pnlDiller.Controls.Add(btnDegistir);
        pnlDiller.Controls.Add(lblHedefDil);
        pnlDiller.Controls.Add(cmbHedefDil);

        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Margin = new Padding(3, 9, 3, 0);
        lblKaynakDil.Text = "Kaynak dil:";

        cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynakDil.Width = 230;
        cmbKaynakDil.Margin = new Padding(3, 5, 6, 3);
        cmbKaynakDil.SelectedIndexChanged += cmbDil_SelectedIndexChanged;

        btnDegistir.Text = "⇄";
        btnDegistir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDegistir.Size = new Size(46, 34);
        btnDegistir.Margin = new Padding(6, 2, 12, 3);
        btnDegistir.Click += btnDegistir_Click;
        toolTip.SetToolTip(btnDegistir, "Dilleri ve metinleri yer değiştir");

        lblHedefDil.AutoSize = true;
        lblHedefDil.Margin = new Padding(3, 9, 3, 0);
        lblHedefDil.Text = "Hedef dil:";

        cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedefDil.Width = 230;
        cmbHedefDil.Margin = new Padding(3, 5, 3, 3);
        cmbHedefDil.SelectedIndexChanged += cmbDil_SelectedIndexChanged;

        // ---------------- Metin kutuları ----------------
        tblMetinler.ColumnCount = 2;
        tblMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetinler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetinler.RowCount = 1;
        tblMetinler.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMetinler.Controls.Add(grpKaynak, 0, 0);
        tblMetinler.Controls.Add(grpSonuc, 1, 0);
        tblMetinler.Dock = DockStyle.Fill;
        tblMetinler.Margin = new Padding(0);

        grpKaynak.Text = "Çevrilecek metin";
        grpKaynak.Dock = DockStyle.Fill;
        grpKaynak.Padding = new Padding(8, 4, 8, 6);
        grpKaynak.Controls.Add(txtKaynak);
        grpKaynak.Controls.Add(lblKarakter);

        txtKaynak.Dock = DockStyle.Fill;
        txtKaynak.Multiline = true;
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Font = new Font("Segoe UI", 11.5F);
        txtKaynak.PlaceholderText = "Metni buraya yazın…  (Ctrl+Enter: çevir)";
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        txtKaynak.KeyDown += txtKaynak_KeyDown;

        lblKarakter.Dock = DockStyle.Bottom;
        lblKarakter.Height = 22;
        lblKarakter.TextAlign = ContentAlignment.MiddleRight;
        lblKarakter.ForeColor = Color.DimGray;
        lblKarakter.Text = "0 / 500 bayt";

        grpSonuc.Text = "Çeviri";
        grpSonuc.Dock = DockStyle.Fill;
        grpSonuc.Padding = new Padding(8, 4, 8, 6);
        grpSonuc.Controls.Add(txtSonuc);
        grpSonuc.Controls.Add(lblSonucBilgi);

        txtSonuc.Dock = DockStyle.Fill;
        txtSonuc.Multiline = true;
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.BackColor = Color.FromArgb(246, 249, 252);
        txtSonuc.Font = new Font("Segoe UI", 11.5F);

        lblSonucBilgi.Dock = DockStyle.Bottom;
        lblSonucBilgi.Height = 22;
        lblSonucBilgi.TextAlign = ContentAlignment.MiddleLeft;
        lblSonucBilgi.ForeColor = Color.DimGray;
        lblSonucBilgi.Text = "";

        // ---------------- İşlem düğmeleri ----------------
        pnlDugmeler.AutoSize = true;
        pnlDugmeler.Dock = DockStyle.Fill;
        pnlDugmeler.Margin = new Padding(0, 4, 0, 4);
        pnlDugmeler.Controls.Add(btnCevir);
        pnlDugmeler.Controls.Add(btnIptal);
        pnlDugmeler.Controls.Add(btnTemizle);
        pnlDugmeler.Controls.Add(btnKopyala);
        pnlDugmeler.Controls.Add(btnSesliOku);

        btnCevir.Text = "Çevir";
        btnCevir.Size = new Size(130, 38);
        btnCevir.BackColor = Color.FromArgb(41, 128, 185);
        btnCevir.ForeColor = Color.White;
        btnCevir.FlatStyle = FlatStyle.Flat;
        btnCevir.FlatAppearance.BorderSize = 0;
        btnCevir.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
        btnCevir.Click += btnCevir_Click;
        toolTip.SetToolTip(btnCevir, "Metni çevir (Ctrl+Enter)");

        btnIptal.Text = "İptal";
        btnIptal.Size = new Size(100, 38);
        btnIptal.Enabled = false;
        btnIptal.Click += btnIptal_Click;
        toolTip.SetToolTip(btnIptal, "Süren çeviri isteğini iptal et");

        btnTemizle.Text = "Temizle";
        btnTemizle.Size = new Size(100, 38);
        btnTemizle.Click += btnTemizle_Click;

        btnKopyala.Text = "Kopyala";
        btnKopyala.Size = new Size(100, 38);
        btnKopyala.Click += btnKopyala_Click;
        toolTip.SetToolTip(btnKopyala, "Çeviriyi panoya kopyala");

        btnSesliOku.Text = "🔊 Sesli Oku";
        btnSesliOku.Size = new Size(130, 38);
        btnSesliOku.Click += btnSesliOku_Click;
        toolTip.SetToolTip(btnSesliOku, "Çeviriyi hedef dildeki sesle oku");

        // ---------------- Geçmiş ----------------
        grpGecmis.Text = "Çeviri geçmişi  (çift tıklayın: tekrar yükle)";
        grpGecmis.Dock = DockStyle.Fill;
        grpGecmis.Padding = new Padding(8, 4, 8, 6);
        grpGecmis.Controls.Add(lvGecmis);
        grpGecmis.Controls.Add(pnlGecmisDugmeler);

        lvGecmis.Dock = DockStyle.Fill;
        lvGecmis.View = View.Details;
        lvGecmis.FullRowSelect = true;
        lvGecmis.GridLines = true;
        lvGecmis.MultiSelect = false;
        lvGecmis.HideSelection = false;
        lvGecmis.Columns.AddRange(new[] { colSaat, colDiller, colKaynak, colCeviri });
        lvGecmis.DoubleClick += lvGecmis_DoubleClick;
        lvGecmis.Resize += lvGecmis_Resize;
        colSaat.Text = "Saat";
        colSaat.Width = 120;
        colDiller.Text = "Diller";
        colDiller.Width = 80;
        colKaynak.Text = "Metin";
        colKaynak.Width = 300;
        colCeviri.Text = "Çeviri";
        colCeviri.Width = 300;

        pnlGecmisDugmeler.Dock = DockStyle.Bottom;
        pnlGecmisDugmeler.AutoSize = true;
        pnlGecmisDugmeler.Padding = new Padding(0, 4, 0, 0);
        pnlGecmisDugmeler.Controls.Add(btnGecmisKaydet);
        pnlGecmisDugmeler.Controls.Add(btnGecmisTemizle);
        pnlGecmisDugmeler.Controls.Add(lblGecmisBilgi);

        btnGecmisKaydet.Text = "Dosyaya Kaydet (.txt)";
        btnGecmisKaydet.Size = new Size(170, 32);
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;

        btnGecmisTemizle.Text = "Geçmişi Temizle";
        btnGecmisTemizle.Size = new Size(140, 32);
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;

        lblGecmisBilgi.AutoSize = true;
        lblGecmisBilgi.Margin = new Padding(10, 9, 3, 0);
        lblGecmisBilgi.ForeColor = Color.DimGray;

        // ---------------- Form ----------------
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 700);
        MinimumSize = new Size(820, 600);
        Controls.Add(tblAna);
        Controls.Add(pnlDurum);
        Font = new Font("Segoe UI", 9.75F);
        StartPosition = FormStartPosition.CenterScreen;
        Name = "MainForm";
        Text = "Çok Dilli Sözlük ve Çeviri — YMH219";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;

        pnlDurum.ResumeLayout(false);
        pnlDiller.ResumeLayout(false);
        pnlDiller.PerformLayout();
        grpKaynak.ResumeLayout(false);
        grpKaynak.PerformLayout();
        grpSonuc.ResumeLayout(false);
        grpSonuc.PerformLayout();
        tblMetinler.ResumeLayout(false);
        pnlDugmeler.ResumeLayout(false);
        pnlGecmisDugmeler.ResumeLayout(false);
        pnlGecmisDugmeler.PerformLayout();
        grpGecmis.ResumeLayout(false);
        grpGecmis.PerformLayout();
        tblAna.ResumeLayout(false);
        tblAna.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Panel pnlDurum;
    private Label lblDurum;
    private ProgressBar prgIstek;
    private TableLayoutPanel tblAna;
    private FlowLayoutPanel pnlDiller;
    private Label lblKaynakDil;
    private ComboBox cmbKaynakDil;
    private Button btnDegistir;
    private Label lblHedefDil;
    private ComboBox cmbHedefDil;
    private TableLayoutPanel tblMetinler;
    private GroupBox grpKaynak;
    private TextBox txtKaynak;
    private Label lblKarakter;
    private GroupBox grpSonuc;
    private TextBox txtSonuc;
    private Label lblSonucBilgi;
    private FlowLayoutPanel pnlDugmeler;
    private Button btnCevir;
    private Button btnIptal;
    private Button btnTemizle;
    private Button btnKopyala;
    private Button btnSesliOku;
    private GroupBox grpGecmis;
    private ListView lvGecmis;
    private ColumnHeader colSaat;
    private ColumnHeader colDiller;
    private ColumnHeader colKaynak;
    private ColumnHeader colCeviri;
    private FlowLayoutPanel pnlGecmisDugmeler;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
    private Label lblGecmisBilgi;
    private ToolTip toolTip;
}

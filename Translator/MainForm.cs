using System.Text;
using Translator.Models;
using Translator.Services;

namespace Translator;

public partial class MainForm : Form
{
    // Durum çubuğu renkleri
    private static readonly Color RenkHazir = Color.FromArgb(52, 73, 94);
    private static readonly Color RenkCalisiyor = Color.FromArgb(211, 132, 0);
    private static readonly Color RenkBasarili = Color.FromArgb(39, 155, 96);
    private static readonly Color RenkHata = Color.FromArgb(192, 57, 43);

    private readonly CeviriServisi _ceviriServisi;
    private readonly GecmisServisi _gecmis = new();
    private readonly SesliOkumaServisi _sesliOkuma = new();
    private CancellationTokenSource? _iptalKaynagi;

    public MainForm()
    {
        InitializeComponent();
        _ceviriServisi = new CeviriServisi(Ayarlar.Yukle());
        _sesliOkuma.OkumaBitti += (_, _) =>
        {
            // MediaPlayer olayları arka plan iş parçacığından gelir; arayüze form iş parçacığında dokunulur.
            if (IsHandleCreated && !IsDisposed)
                BeginInvoke(() => btnSesliOku.Text = "🔊 Sesli Oku");
        };
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        cmbKaynakDil.Items.AddRange(Dil.Liste.ToArray<object>());
        cmbHedefDil.Items.AddRange(Dil.Liste.ToArray<object>());
        cmbKaynakDil.SelectedItem = Dil.KodaGoreBul("en");
        cmbHedefDil.SelectedItem = Dil.KodaGoreBul("tr");

        if (!_gecmis.Yukle())
            DurumGoster("Geçmiş dosyası okunamadı, boş geçmişle başlandı.", RenkHata);
        else
            DurumGoster($"Hazır — servis: {_ceviriServisi.Ad} (ücretsiz, anahtarsız)", RenkHazir);

        GecmisiListele();
        lvGecmis_Resize(null, EventArgs.Empty);
        KarakterSayaciniGuncelle();
        ActiveControl = txtKaynak;
    }

    // ===================== Çeviri =====================

    private async void btnCevir_Click(object? sender, EventArgs e) => await CevirAsync();

    private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // metne satır sonu eklenmesin
            if (btnCevir.Enabled)
                btnCevir.PerformClick();
        }
        else if (e.Control && e.KeyCode == Keys.A)
        {
            txtKaynak.SelectAll();
            e.SuppressKeyPress = true;
        }
    }

    private async Task CevirAsync()
    {
        if (cmbKaynakDil.SelectedItem is not Dil kaynak || cmbHedefDil.SelectedItem is not Dil hedef)
        {
            HataGoster(new CeviriException(CeviriHataTuru.GecersizGirdi, "Kaynak ve hedef dili seçin."));
            return;
        }

        _iptalKaynagi?.Dispose();
        _iptalKaynagi = new CancellationTokenSource();
        IstekDurumu(true);
        DurumGoster($"Çevriliyor… ({kaynak.Ad} → {hedef.Ad})", RenkCalisiyor);

        try
        {
            // Ağ isteği arka planda beklenir; bu sırada form hareket ettirilebilir,
            // yazı yazılabilir ve "İptal" düğmesine basılabilir.
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(
                txtKaynak.Text, kaynak.Kod, hedef.Kod, _iptalKaynagi.Token);

            txtSonuc.Text = sonuc.CevrilenMetin;
            lblSonucBilgi.Text = SonucBilgisi(sonuc);
            DurumGoster($"Çeviri tamamlandı ({kaynak.Ad} → {hedef.Ad})", RenkBasarili);

            _gecmis.Ekle(CeviriKaydi.SonuctanOlustur(sonuc));
            GecmisiListele();
            GecmisiDiskeYaz();
        }
        catch (OperationCanceledException)
        {
            DurumGoster("Çeviri iptal edildi.", RenkHazir);
        }
        catch (CeviriException ex)
        {
            IstekDurumu(false); // mesaj kutusu açıkken ilerleme çubuğu dönmesin
            HataGoster(ex);
        }
        finally
        {
            IstekDurumu(false);
        }
    }

    private static string SonucBilgisi(CeviriSonucu s)
    {
        var sb = new StringBuilder();
        sb.Append($"{s.KaynakDil} → {s.HedefDil}  ·  {s.Sure.TotalMilliseconds:0} ms");
        if (s.Eslesme is double m)
            sb.Append($"  ·  eşleşme %{m * 100:0}");
        return sb.ToString();
    }

    private void btnIptal_Click(object? sender, EventArgs e) => _iptalKaynagi?.Cancel();

    /// <summary>İstek sürerken düğmelerin durumunu ayarlar.</summary>
    private void IstekDurumu(bool suruyor)
    {
        btnCevir.Enabled = !suruyor;
        btnCevir.BackColor = suruyor ? Color.Silver : Color.FromArgb(41, 128, 185);
        btnIptal.Enabled = suruyor;
        btnDegistir.Enabled = !suruyor;
        cmbKaynakDil.Enabled = !suruyor;
        cmbHedefDil.Enabled = !suruyor;
        prgIstek.Visible = suruyor;
        UseWaitCursor = false;
        Cursor = suruyor ? Cursors.AppStarting : Cursors.Default;
    }

    // ===================== Diğer düğmeler =====================

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        object? k = cmbKaynakDil.SelectedItem;
        cmbKaynakDil.SelectedItem = cmbHedefDil.SelectedItem;
        cmbHedefDil.SelectedItem = k;

        // Çeviri varsa yeni kaynak metin o olsun (geri çeviri için).
        if (txtSonuc.TextLength > 0)
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblSonucBilgi.Text = "";
        }
        txtKaynak.Focus();
    }

    private void cmbDil_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbKaynakDil.SelectedItem is Dil k && cmbHedefDil.SelectedItem is Dil h && k.Kod == h.Kod)
            DurumGoster("Kaynak ve hedef dil aynı — farklı bir dil seçin.", RenkHata);
        else if (cmbKaynakDil.SelectedItem is Dil && cmbHedefDil.SelectedItem is Dil && btnCevir.Enabled)
            DurumGoster("Hazır", RenkHazir);
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _sesliOkuma.Durdur();
        txtKaynak.Clear();
        txtSonuc.Clear();
        lblSonucBilgi.Text = "";
        DurumGoster("Hazır", RenkHazir);
        txtKaynak.Focus();
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumGoster("Kopyalanacak bir çeviri yok.", RenkHata);
            return;
        }
        try
        {
            Clipboard.SetText(txtSonuc.Text);
            DurumGoster("Çeviri panoya kopyalandı.", RenkBasarili);
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            DurumGoster("Pano şu an başka bir uygulama tarafından kullanılıyor, tekrar deneyin.", RenkHata);
        }
    }

    private async void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (_sesliOkuma.OkuyorMu)
        {
            _sesliOkuma.Durdur();
            return;
        }
        if (txtSonuc.TextLength == 0)
        {
            DurumGoster("Okunacak bir çeviri yok.", RenkHata);
            return;
        }

        string kultur = (cmbHedefDil.SelectedItem as Dil)?.Kultur ?? "en-US";
        btnSesliOku.Enabled = false;
        try
        {
            var (ses, uyumlu) = await _sesliOkuma.OkuAsync(txtSonuc.Text, kultur);
            btnSesliOku.Text = "⏹ Durdur";
            DurumGoster(uyumlu
                ? $"Sesli okunuyor: {ses}"
                : $"Bu dil için kurulu ses yok, varsayılan ses kullanılıyor: {ses}",
                uyumlu ? RenkBasarili : RenkCalisiyor);
        }
        catch (InvalidOperationException ex)
        {
            DurumGoster("Sesli okuma başarısız.", RenkHata);
            MessageBox.Show(this, ex.Message, "Sesli okuma", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnSesliOku.Enabled = true;
        }
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e) => KarakterSayaciniGuncelle();

    private void KarakterSayaciniGuncelle()
    {
        int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text.Trim());
        int sinir = _ceviriServisi.AzamiBayt;
        lblKarakter.Text = $"{txtKaynak.TextLength} karakter  ·  {bayt} / {sinir} bayt";
        lblKarakter.ForeColor = bayt > sinir ? RenkHata : Color.DimGray;
    }

    // ===================== Geçmiş =====================

    private void GecmisiListele()
    {
        lvGecmis.BeginUpdate();
        lvGecmis.Items.Clear();
        foreach (CeviriKaydi k in _gecmis.Kayitlar)
        {
            var oge = new ListViewItem(k.Tarih.ToString("dd.MM HH:mm:ss")) { Tag = k };
            oge.SubItems.Add($"{k.KaynakDil} → {k.HedefDil}");
            oge.SubItems.Add(TekSatir(k.KaynakMetin));
            oge.SubItems.Add(TekSatir(k.CevrilenMetin));
            lvGecmis.Items.Add(oge);
        }
        lvGecmis.EndUpdate();
        lblGecmisBilgi.Text = $"{_gecmis.Kayitlar.Count} kayıt";
    }

    /// <summary>Metin ve çeviri sütunları kalan genişliği eşit paylaşsın.</summary>
    private void lvGecmis_Resize(object? sender, EventArgs e)
    {
        int kalan = lvGecmis.ClientSize.Width - colSaat.Width - colDiller.Width - 4;
        if (kalan > 200)
        {
            colKaynak.Width = kalan / 2;
            colCeviri.Width = kalan - colKaynak.Width;
        }
    }

    private static string TekSatir(string s) => s.ReplaceLineEndings(" ");

    private void lvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (lvGecmis.SelectedItems.Count == 0 || lvGecmis.SelectedItems[0].Tag is not CeviriKaydi k)
            return;

        cmbKaynakDil.SelectedItem = Dil.KodaGoreBul(k.KaynakDil) ?? cmbKaynakDil.SelectedItem;
        cmbHedefDil.SelectedItem = Dil.KodaGoreBul(k.HedefDil) ?? cmbHedefDil.SelectedItem;
        txtKaynak.Text = k.KaynakMetin;
        txtSonuc.Text = k.CevrilenMetin;
        lblSonucBilgi.Text = $"Geçmişten yüklendi · {k.Tarih:dd.MM.yyyy HH:mm}";
        DurumGoster("Geçmişteki çeviri yüklendi.", RenkHazir);
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
        {
            DurumGoster("Kaydedilecek geçmiş yok.", RenkHata);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Title = "Çeviri geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt",
        };
        if (dlg.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            _gecmis.MetinOlarakAktar(dlg.FileName);
            DurumGoster($"Geçmiş kaydedildi: {Path.GetFileName(dlg.FileName)}", RenkBasarili);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show("Dosya kaydedilemedi:\n" + ex.Message, "Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (_gecmis.Kayitlar.Count == 0)
            return;
        if (MessageBox.Show("Tüm çeviri geçmişi silinsin mi?", "Geçmişi temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _gecmis.Temizle();
        GecmisiListele();
        GecmisiDiskeYaz();
        DurumGoster("Geçmiş temizlendi.", RenkHazir);
    }

    private void GecmisiDiskeYaz()
    {
        try
        {
            _gecmis.Kaydet();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumGoster("Uyarı: geçmiş dosyaya yazılamadı (" + ex.Message + ")", RenkHata);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptalKaynagi?.Cancel();
        _sesliOkuma.Durdur();
        GecmisiDiskeYaz();
    }

    // ===================== Geri bildirim =====================

    private void DurumGoster(string metin, Color renk)
    {
        lblDurum.Text = metin;
        pnlDurum.BackColor = renk;
    }

    private void HataGoster(CeviriException ex)
    {
        (string baslik, MessageBoxIcon ikon) = ex.Tur switch
        {
            CeviriHataTuru.GecersizGirdi => ("Eksik veya hatalı giriş", MessageBoxIcon.Warning),
            CeviriHataTuru.BaglantiYok => ("Bağlantı hatası", MessageBoxIcon.Error),
            CeviriHataTuru.ZamanAsimi => ("Zaman aşımı", MessageBoxIcon.Error),
            CeviriHataTuru.KotaDoldu => ("Kota doldu", MessageBoxIcon.Warning),
            _ => ("Servis hatası", MessageBoxIcon.Error),
        };

        DurumGoster(baslik + ": " + ex.Message.Split('\n')[0], RenkHata);
        MessageBox.Show(this, ex.Message, baslik, MessageBoxButtons.OK, ikon);
    }
}

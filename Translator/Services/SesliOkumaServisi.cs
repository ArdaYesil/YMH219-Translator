using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.Media.SpeechSynthesis;

namespace Translator.Services;

/// <summary>
/// Çevrilen metni Windows'un konuşma sentezleyicisiyle (Windows.Media.SpeechSynthesis) sesli okur.
/// Sentezleyici metni bir ses akışına çevirir, MediaPlayer bu akışı çalar.
/// Hedef dile uygun kurulu bir ses (ör. Türkçe için "Microsoft Tolga") varsa onu seçer.
///
/// Not: Eski System.Speech (SAPI) yalnızca masaüstü seslerini görür; Türkçe gibi sesler
/// Windows'ta çoğunlukla yalnızca bu yeni (OneCore) motorda kuruludur.
/// </summary>
public sealed class SesliOkumaServisi : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();
    private readonly MediaPlayer _oynatici = new();
    private SpeechSynthesisStream? _akis;

    public bool OkuyorMu { get; private set; }

    /// <summary>Okuma bitince, durdurulunca veya çalma hatasında tetiklenir (arka plan iş parçacığından gelebilir).</summary>
    public event EventHandler? OkumaBitti;

    public SesliOkumaServisi()
    {
        _oynatici.MediaEnded += (_, _) => Bitti();
        _oynatici.MediaFailed += (_, _) => Bitti();
    }

    /// <summary>Metni ses akışına çevirir ve çalmaya başlar (çalma bitmeden döner).</summary>
    /// <returns>Kullanılan sesin adı ve bu sesin hedef dile uyup uymadığı.</returns>
    /// <exception cref="InvalidOperationException">Kurulu ses yoksa veya sentez başarısızsa.</exception>
    public async Task<(string SesAdi, bool DilUyumlu)> OkuAsync(string metin, string kultur)
    {
        Durdur();

        IReadOnlyList<VoiceInformation> sesler;
        try
        {
            sesler = SpeechSynthesizer.AllVoices;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Windows konuşma servisine erişilemedi.", ex);
        }
        if (sesler.Count == 0)
            throw new InvalidOperationException("Bilgisayarda kurulu bir konuşma sesi bulunamadı.");

        // Önce tam kültür (tr-TR), sonra yalnızca dil (tr) eşleşmesi aranır.
        string dil = kultur.Split('-')[0];
        VoiceInformation? ses =
            sesler.FirstOrDefault(v => v.Language.Equals(kultur, StringComparison.OrdinalIgnoreCase)) ??
            sesler.FirstOrDefault(v => v.Language.Split('-')[0].Equals(dil, StringComparison.OrdinalIgnoreCase));

        bool uyumlu = ses != null;
        ses ??= SpeechSynthesizer.DefaultVoice ?? sesler[0];
        _sentezleyici.Voice = ses;

        try
        {
            _akis = await _sentezleyici.SynthesizeTextToStreamAsync(metin);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Metin sese dönüştürülemedi: " + ex.Message, ex);
        }

        _oynatici.Source = MediaSource.CreateFromStream(_akis, _akis.ContentType);
        _oynatici.Play();
        OkuyorMu = true;
        return (ses.DisplayName, uyumlu);
    }

    public void Durdur()
    {
        _oynatici.Pause();
        _oynatici.Source = null;
        _akis?.Dispose();
        _akis = null;
        Bitti();
    }

    private void Bitti()
    {
        if (!OkuyorMu) return;
        OkuyorMu = false;
        OkumaBitti?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        Durdur();
        _oynatici.Dispose();
        _sentezleyici.Dispose();
    }
}

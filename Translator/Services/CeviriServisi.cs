using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// MyMemory çeviri API'si (https://mymemory.translated.net) ile çeviri yapar.
/// Anahtar gerektirmez: GET https://api.mymemory.translated.net/get?q=...&amp;langpair=en|tr
///
/// Örnek cevap:
/// { "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
///   "quotaFinished": false, "responseStatus": 200, "responseDetails": "" }
/// </summary>
public sealed class CeviriServisi : ICeviriServisi, IDisposable
{
    private const string AdresTabani = "https://api.mymemory.translated.net/get";

    // Tek bir HttpClient tüm istekler için yeniden kullanılır (her istekte yeni nesne
    // oluşturmak soket tüketir).
    private readonly HttpClient _http;
    private readonly TimeSpan _zamanAsimi;
    private readonly string _eposta;

    public string Ad => "MyMemory";
    public int AzamiBayt => 500;

    public CeviriServisi(Ayarlar ayarlar)
    {
        _zamanAsimi = TimeSpan.FromSeconds(ayarlar.ZamanAsimiSaniye);
        _eposta = ayarlar.Eposta.Trim();

        _http = new HttpClient
        {
            // Zaman aşımını kendimiz yönetiyoruz ki kullanıcı iptali ile ayırt edebilelim.
            Timeout = Timeout.InfiniteTimeSpan,
        };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil,
        CancellationToken iptal = default)
    {
        metin = metin.Trim();
        GirdiyiDogrula(metin, kaynakDil, hedefDil);

        string adres = AdresOlustur(metin, kaynakDil, hedefDil);

        // Kullanıcının "İptal" düğmesi + zaman aşımı tek bir belirteçte birleşir.
        using var zamanAsimiKaynagi = new CancellationTokenSource(_zamanAsimi);
        using var birlesik = CancellationTokenSource.CreateLinkedTokenSource(iptal, zamanAsimiKaynagi.Token);

        var kronometre = Stopwatch.StartNew();
        string json;
        HttpStatusCode durum;
        try
        {
            // await: istek sürerken arayüz iş parçacığı serbest kalır, form donmaz.
            using HttpResponseMessage cevap = await _http.GetAsync(adres, birlesik.Token);
            durum = cevap.StatusCode;
            json = await cevap.Content.ReadAsStringAsync(birlesik.Token);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            throw; // Kullanıcı iptal etti: hata değil, form sessizce karşılar.
        }
        catch (OperationCanceledException ex)
        {
            throw new CeviriException(CeviriHataTuru.ZamanAsimi,
                $"Servis {_zamanAsimi.TotalSeconds:0} saniye içinde cevap vermedi.\n" +
                "İnternet bağlantınız yavaş olabilir; biraz sonra tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriException(CeviriHataTuru.BaglantiYok,
                "Çeviri servisine bağlanılamadı.\n" +
                "İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        kronometre.Stop();

        if (durum == HttpStatusCode.TooManyRequests)
            throw KotaHatasi();
        if (!IsSuccess(durum) && string.IsNullOrWhiteSpace(json))
            throw new CeviriException(CeviriHataTuru.ServisHatasi,
                $"Çeviri servisi hata döndürdü (HTTP {(int)durum}).");

        return CevabiCozumle(json, metin, kaynakDil, hedefDil, kronometre.Elapsed);
    }

    private static bool IsSuccess(HttpStatusCode durum) => (int)durum is >= 200 and < 300;

    private void GirdiyiDogrula(string metin, string kaynakDil, string hedefDil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriException(CeviriHataTuru.GecersizGirdi, "Çevrilecek bir metin yazın.");

        if (string.IsNullOrWhiteSpace(kaynakDil) || string.IsNullOrWhiteSpace(hedefDil))
            throw new CeviriException(CeviriHataTuru.GecersizGirdi, "Kaynak ve hedef dili seçin.");

        if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
            throw new CeviriException(CeviriHataTuru.GecersizGirdi,
                "Kaynak ve hedef dil aynı. Farklı bir hedef dil seçin.");

        int bayt = Encoding.UTF8.GetByteCount(metin);
        if (bayt > AzamiBayt)
            throw new CeviriException(CeviriHataTuru.GecersizGirdi,
                $"Metin çok uzun ({bayt} bayt). MyMemory tek istekte en fazla {AzamiBayt} bayt çevirir.\n" +
                "Metni kısaltın veya parçalara bölün.");
    }

    private string AdresOlustur(string metin, string kaynakDil, string hedefDil)
    {
        var sb = new StringBuilder(AdresTabani);
        sb.Append("?q=").Append(Uri.EscapeDataString(metin));
        sb.Append("&langpair=").Append(Uri.EscapeDataString($"{kaynakDil}|{hedefDil}"));
        if (_eposta.Length > 0)
            sb.Append("&de=").Append(Uri.EscapeDataString(_eposta));
        return sb.ToString();
    }

    /// <summary>System.Text.Json ile cevabı çözümler.</summary>
    private static CeviriSonucu CevabiCozumle(string json, string metin, string kaynakDil,
        string hedefDil, TimeSpan sure)
    {
        JsonDocument belge;
        try
        {
            belge = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new CeviriException(CeviriHataTuru.ServisHatasi,
                "Servisten beklenmeyen bir cevap geldi (JSON okunamadı).", ex);
        }

        using (belge)
        {
            JsonElement kok = belge.RootElement;

            if (kok.TryGetProperty("quotaFinished", out var kota) && kota.ValueKind == JsonValueKind.True)
                throw KotaHatasi();

            // responseStatus bazen sayı (200), bazen metin ("403") olarak geliyor.
            int durum = SayiOku(kok, "responseStatus") ?? 0;
            string detay = MetinOku(kok, "responseDetails");

            if (durum == 429)
                throw KotaHatasi();
            if (durum != 200)
            {
                string aciklama = string.IsNullOrWhiteSpace(detay) ? $"Kod {durum}" : detay;
                if (aciklama.Contains("LANGUAGE", StringComparison.OrdinalIgnoreCase))
                    throw new CeviriException(CeviriHataTuru.GecersizGirdi,
                        "Seçilen dil çifti servis tarafından desteklenmiyor.\n\nServis cevabı: " + aciklama);
                throw new CeviriException(CeviriHataTuru.ServisHatasi,
                    "Çeviri servisi isteği reddetti.\n\nServis cevabı: " + aciklama);
            }

            if (!kok.TryGetProperty("responseData", out var veri) || veri.ValueKind != JsonValueKind.Object)
                throw new CeviriException(CeviriHataTuru.ServisHatasi,
                    "Servis cevabında çeviri bulunamadı.");

            // Servis bazen &#39; gibi HTML kodlu karakterler döndürür.
            string ceviri = WebUtility.HtmlDecode(MetinOku(veri, "translatedText")).Trim();
            if (ceviri.Length == 0)
                throw new CeviriException(CeviriHataTuru.ServisHatasi, "Servis boş bir çeviri döndürdü.");

            double? eslesme = veri.TryGetProperty("match", out var m) && m.ValueKind == JsonValueKind.Number
                ? m.GetDouble()
                : null;

            return new CeviriSonucu
            {
                KaynakMetin = metin,
                CevrilenMetin = ceviri,
                KaynakDil = kaynakDil,
                HedefDil = hedefDil,
                Eslesme = eslesme,
                Sure = sure,
            };
        }
    }

    private static int? SayiOku(JsonElement nesne, string ad)
    {
        if (!nesne.TryGetProperty(ad, out var e)) return null;
        if (e.ValueKind == JsonValueKind.Number && e.TryGetInt32(out int n)) return n;
        if (e.ValueKind == JsonValueKind.String && int.TryParse(e.GetString(), out n)) return n;
        return null;
    }

    private static string MetinOku(JsonElement nesne, string ad) =>
        nesne.TryGetProperty(ad, out var e) && e.ValueKind == JsonValueKind.String
            ? e.GetString() ?? ""
            : "";

    private static CeviriException KotaHatasi() => new(CeviriHataTuru.KotaDoldu,
        "MyMemory günlük ücretsiz çeviri kotası doldu.\n" +
        "Yarın tekrar deneyin veya ayarlar.json dosyasına e-posta adresinizi yazarak kotayı artırın.");

    public void Dispose() => _http.Dispose();
}

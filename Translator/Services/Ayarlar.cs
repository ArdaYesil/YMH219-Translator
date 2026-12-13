using System.Text.Json;

namespace Translator.Services;

/// <summary>
/// Uygulama ayarları. Program klasöründeki ayarlar.json dosyasından okunur;
/// dosya yoksa varsayılanlar kullanılır. ayarlar.json kişisel bilgi (e-posta / anahtar)
/// içerebileceği için .gitignore ile depoya yüklenmez, örneği ayarlar.ornek.json'dadır.
/// </summary>
public sealed class Ayarlar
{
    /// <summary>
    /// İsteğe bağlı. MyMemory'ye "de" parametresiyle gönderilirse günlük ücretsiz kota
    /// 5.000 kelimeden 50.000 kelimeye çıkar. Boş bırakılırsa anahtarsız kullanılır.
    /// </summary>
    public string Eposta { get; set; } = "";

    public int ZamanAsimiSaniye { get; set; } = 15;

    public const string DosyaAdi = "ayarlar.json";

    public static Ayarlar Yukle()
    {
        string yol = Path.Combine(AppContext.BaseDirectory, DosyaAdi);
        if (!File.Exists(yol))
            return new Ayarlar();

        try
        {
            var ayarlar = JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(yol)) ?? new Ayarlar();
            if (ayarlar.ZamanAsimiSaniye is < 3 or > 120)
                ayarlar.ZamanAsimiSaniye = 15;
            return ayarlar;
        }
        catch (Exception)
        {
            // Bozuk ayar dosyası uygulamayı durdurmasın; varsayılanlarla devam edilir.
            return new Ayarlar();
        }
    }
}

using System.Text;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri geçmişini bellekte tutar, JSON dosyasına kaydeder/yükler ve
/// istenirse okunabilir bir .txt dosyasına aktarır.
/// </summary>
public sealed class GecmisServisi
{
    private const int AzamiKayit = 200;

    private static readonly JsonSerializerOptions JsonAyar = new()
    {
        WriteIndented = true,
        // Türkçe karakterler ü gibi kaçışlanmadan, okunabilir kaydedilsin.
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly List<CeviriKaydi> _kayitlar = new();

    /// <summary>Geçmişin otomatik kaydedildiği dosya: %AppData%\YMH219-Translator\gecmis.json</summary>
    public string DosyaYolu { get; }

    /// <summary>En yeni kayıt başta olacak şekilde.</summary>
    public IReadOnlyList<CeviriKaydi> Kayitlar => _kayitlar;

    public GecmisServisi(string? dosyaYolu = null)
    {
        DosyaYolu = dosyaYolu ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-Translator", "gecmis.json");
    }

    public void Ekle(CeviriKaydi kayit)
    {
        _kayitlar.Insert(0, kayit);
        if (_kayitlar.Count > AzamiKayit)
            _kayitlar.RemoveRange(AzamiKayit, _kayitlar.Count - AzamiKayit);
    }

    public void Temizle() => _kayitlar.Clear();

    /// <summary>Kayıtlı geçmişi yükler. Dosya yoksa veya bozuksa boş geçmişle başlar.</summary>
    /// <returns>Dosya bozuk olduğu için okunamadıysa false.</returns>
    public bool Yukle()
    {
        _kayitlar.Clear();
        if (!File.Exists(DosyaYolu))
            return true;

        try
        {
            var liste = JsonSerializer.Deserialize<List<CeviriKaydi>>(File.ReadAllText(DosyaYolu, Encoding.UTF8));
            if (liste != null)
                _kayitlar.AddRange(liste.Take(AzamiKayit));
            return true;
        }
        catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <exception cref="IOException">Dosya yazılamazsa.</exception>
    public void Kaydet()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(DosyaYolu)!);
        File.WriteAllText(DosyaYolu, JsonSerializer.Serialize(_kayitlar, JsonAyar), Encoding.UTF8);
    }

    /// <summary>Geçmişi kullanıcının seçtiği .txt dosyasına okunabilir biçimde yazar.</summary>
    public void MetinOlarakAktar(string yol)
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219-Translator — Çeviri Geçmişi");
        sb.AppendLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine(new string('=', 50));
        foreach (var k in _kayitlar.AsEnumerable().Reverse())
        {
            sb.AppendLine();
            sb.AppendLine($"[{k.Tarih:dd.MM.yyyy HH:mm:ss}]  {k.KaynakDil} → {k.HedefDil}");
            sb.AppendLine($"  {k.KaynakMetin}");
            sb.AppendLine($"  ⇒ {k.CevrilenMetin}");
        }
        File.WriteAllText(yol, sb.ToString(), Encoding.UTF8);
    }
}

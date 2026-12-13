namespace Translator.Models;

/// <summary>Bir dili temsil eder: API'ye gönderilen ISO kodu ve kullanıcıya gösterilen adı.</summary>
public sealed class Dil
{
    public string Kod { get; }
    public string Ad { get; }

    /// <summary>Sesli okumada uygun sesi bulmak için kültür adı (ör. "tr-TR").</summary>
    public string Kultur { get; }

    public Dil(string kod, string ad, string kultur)
    {
        Kod = kod;
        Ad = ad;
        Kultur = kultur;
    }

    // ComboBox bu metni gösterir.
    public override string ToString() => $"{Ad} ({Kod})";

    /// <summary>Uygulamadaki hazır dil listesi.</summary>
    public static IReadOnlyList<Dil> Liste { get; } = new List<Dil>
    {
        new("tr", "Türkçe", "tr-TR"),
        new("en", "İngilizce", "en-US"),
        new("de", "Almanca", "de-DE"),
        new("fr", "Fransızca", "fr-FR"),
        new("es", "İspanyolca", "es-ES"),
        new("it", "İtalyanca", "it-IT"),
        new("pt", "Portekizce", "pt-PT"),
        new("nl", "Felemenkçe", "nl-NL"),
        new("ru", "Rusça", "ru-RU"),
        new("ar", "Arapça", "ar-SA"),
        new("fa", "Farsça", "fa-IR"),
        new("az", "Azerbaycanca", "az-Latn-AZ"),
        new("el", "Yunanca", "el-GR"),
        new("pl", "Lehçe", "pl-PL"),
        new("sv", "İsveççe", "sv-SE"),
        new("ja", "Japonca", "ja-JP"),
        new("ko", "Korece", "ko-KR"),
        new("zh-CN", "Çince (Basitleştirilmiş)", "zh-CN"),
    };

    public static Dil? KodaGoreBul(string kod) =>
        Liste.FirstOrDefault(d => string.Equals(d.Kod, kod, StringComparison.OrdinalIgnoreCase));
}

namespace Translator.Models;

/// <summary>Çeviri geçmişindeki bir satır. JSON dosyasına bu haliyle kaydedilir.</summary>
public sealed class CeviriKaydi
{
    public DateTime Tarih { get; set; }
    public string KaynakDil { get; set; } = "";
    public string HedefDil { get; set; } = "";
    public string KaynakMetin { get; set; } = "";
    public string CevrilenMetin { get; set; } = "";

    public static CeviriKaydi SonuctanOlustur(CeviriSonucu sonuc) => new()
    {
        Tarih = DateTime.Now,
        KaynakDil = sonuc.KaynakDil,
        HedefDil = sonuc.HedefDil,
        KaynakMetin = sonuc.KaynakMetin,
        CevrilenMetin = sonuc.CevrilenMetin,
    };
}

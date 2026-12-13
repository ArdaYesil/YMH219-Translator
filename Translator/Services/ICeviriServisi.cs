using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri servisi sözleşmesi. Form yalnızca bu arayüzü bilir;
/// başka bir API'ye geçmek için yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface ICeviriServisi
{
    /// <summary>Servisin adı (README / durum çubuğu için).</summary>
    string Ad { get; }

    /// <summary>Tek bir istekte çevrilebilecek en büyük metin boyutu (UTF-8 bayt).</summary>
    int AzamiBayt { get; }

    /// <exception cref="CeviriException">Girdi, ağ veya servis hatasında.</exception>
    Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil,
        CancellationToken iptal = default);
}

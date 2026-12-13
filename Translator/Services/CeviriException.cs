namespace Translator.Services;

/// <summary>Hata türü: arayüz, türe göre farklı ikon ve başlık gösterir.</summary>
public enum CeviriHataTuru
{
    GecersizGirdi,
    BaglantiYok,
    ZamanAsimi,
    KotaDoldu,
    ServisHatasi,
}

/// <summary>
/// Çeviri sırasında oluşan, kullanıcıya doğrudan gösterilebilecek anlaşılır hata.
/// Teknik ayrıntı (asıl istisna) InnerException içinde saklanır.
/// </summary>
public sealed class CeviriException : Exception
{
    public CeviriHataTuru Tur { get; }

    public CeviriException(CeviriHataTuru tur, string mesaj, Exception? ic = null)
        : base(mesaj, ic)
    {
        Tur = tur;
    }
}

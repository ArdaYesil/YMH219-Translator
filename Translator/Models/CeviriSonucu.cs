namespace Translator.Models;

/// <summary>Servisten dönen tek bir çevirinin sonucu.</summary>
public sealed class CeviriSonucu
{
    public required string KaynakMetin { get; init; }
    public required string CevrilenMetin { get; init; }
    public required string KaynakDil { get; init; }
    public required string HedefDil { get; init; }

    /// <summary>Çeviri belleğindeki eşleşme oranı (0-1). Servis vermezse null.</summary>
    public double? Eslesme { get; init; }

    /// <summary>İstek süresi (arayüzde gösterilir).</summary>
    public TimeSpan Sure { get; init; }
}

# YMH219-Translator

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi: bir çeviri web servisine (API) bağlanarak kullanıcının yazdığı metni seçilen dile çeviren **çok dilli sözlük ve çeviri** uygulaması (C# / Windows Forms).

Uygulama `HttpClient` ile **MyMemory** çeviri API'sine **asenkron** (`async/await`) istek gönderir, gelen **JSON** cevabını `System.Text.Json` ile çözümler ve sonucu arayüzde gösterir. İstek sürerken arayüz donmaz; ağ veya servis hatasında uygulama kapanmadan anlaşılır bir mesaj verir.

## Kullanılan API

**MyMemory Translation API** — ücretsiz ve **anahtarsız** (API anahtarı gerekmez).

```
GET https://api.mymemory.translated.net/get?q=Hello%20world&langpair=en|tr
```

```json
{ "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
  "quotaFinished": false, "responseStatus": 200, "responseDetails": "" }
```

- Anahtarsız kullanımda günlük ~5.000 kelime kotası vardır. İsteğe bağlı olarak `ayarlar.json` dosyasına e-posta yazılırsa (`de` parametresi) kota 50.000 kelimeye çıkar.
- Tek istekte en fazla **500 bayt** metin çevrilebilir; uygulama bu sınırı sayaçla gösterir ve aşılırsa isteği göndermeden uyarır.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 8 (`net8.0-windows10.0.19041.0`) | Uygulama, Windows 10 API'lerine erişim |
| Windows Forms | Arayüz (TextBox, ComboBox, Button, ListView, ProgressBar) |
| `System.Net.Http.HttpClient` (.NET yerleşik) | Web API çağrısı |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek, iptal ve zaman aşımı |
| `System.Text.Json` (.NET yerleşik) | API cevabını (JSON) çözümleme, geçmişi JSON olarak kaydetme |
| `Windows.Media.SpeechSynthesis` + `MediaPlayer` (Windows yerleşik) | Çevrilen metni sesli okutma |

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/ArdaYesil/YMH219-Translator.git`
2. `YMH219-Translator.sln` dosyasını Visual Studio 2022 (veya daha yeni) ile açın. Ek NuGet paketi gerekmez.
3. `F5` ile çalıştırın.

Komut satırından: `dotnet run --project Translator`

**Gereksinimler**
- Windows 10/11, .NET 8 SDK (veya daha yeni)
- İnternet bağlantısı (çeviri servisi çevrimiçidir)

**İsteğe bağlı ayar dosyası** — API anahtarı / e-posta gibi kişisel bilgiler koda gömülmez:
1. `Translator/ayarlar.ornek.json` dosyasını aynı klasöre `ayarlar.json` adıyla kopyalayın.
2. `Eposta` (kotayı artırmak için) ve `ZamanAsimiSaniye` değerlerini düzenleyin.

`ayarlar.json` **.gitignore** ile depo dışında tutulur; böylece kişisel bilgi GitHub'a yüklenmez. Dosya yoksa uygulama varsayılan ayarlarla (anahtarsız, 15 sn zaman aşımı) çalışır.

## Temel Özellikler

**Çeviri**
- Kaynak ve hedef dili hazır listeden seçme (18 dil: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, Rusça, Arapça, Japonca, Çince …)
- **Çevir** düğmesi veya **Ctrl+Enter** ile çeviri
- İstek sürerken arayüz donmaz: ilerleme çubuğu döner, **İptal** düğmesiyle istek durdurulabilir
- **⇄** düğmesi dilleri ve metinleri yer değiştirir (geri çeviri)
- Karakter / bayt sayacı (500 bayt sınırı aşılınca kırmızı)
- Sonuç altında dil çifti, istek süresi ve çeviri belleği eşleşme oranı
- **Kopyala** (panoya) ve **Temizle**

**İsteğe bağlı geliştirmeler**
- **Çeviri geçmişi:** her çeviri tarihiyle listelenir; çift tıklayınca tekrar yüklenir
- **Geçmişi dosyaya kaydetme:** otomatik olarak `%AppData%\YMH219-Translator\gecmis.json` dosyasına yazılır, açılışta yüklenir; ayrıca **Dosyaya Kaydet (.txt)** ile okunabilir metin olarak dışa aktarılabilir
- **Hazır dil listesi** (ComboBox menüsü)
- **Sesli okutma:** çeviri, hedef dile uygun kurulu Windows sesiyle okunur (yoksa varsayılan ses kullanılır ve bu durum bildirilir)

**Kullanıcı geri bildirimi ve hata yönetimi**
- Üstteki renkli durum çubuğu: *Hazır* (lacivert) · *Çevriliyor…* (turuncu) · *Tamamlandı* (yeşil) · *Hata* (kırmızı)
- Hatalar `CeviriException` ile türlerine ayrılır ve kullanıcıya anlaşılır mesajla gösterilir; uygulama kapanmaz:

| Durum | Mesaj |
|---|---|
| Metin boş, diller aynı, metin 500 bayttan uzun | *Eksik veya hatalı giriş* uyarısı (istek gönderilmez) |
| İnternet yok / servise ulaşılamıyor | *Bağlantı hatası — İnternet bağlantınızı kontrol edin* |
| Servis belirtilen sürede cevap vermedi | *Zaman aşımı* |
| Günlük kota doldu (HTTP 429 / `quotaFinished`) | *Kota doldu* |
| Desteklenmeyen dil çifti, bozuk JSON, boş çeviri | *Servis hatası* (servisin cevabıyla birlikte) |

## Proje Yapısı

```
Translator/
├── Program.cs                     Giriş noktası, beklenmeyen hata yakalayıcı
├── MainForm.cs / .Designer.cs     Arayüz ve olaylar (yalnızca servisleri kullanır)
├── ayarlar.ornek.json             Örnek ayar dosyası (asıl ayarlar.json depoya yüklenmez)
├── Models/
│   ├── Dil.cs                     Dil kodu + adı + ses kültürü, hazır dil listesi
│   ├── CeviriSonucu.cs            Servisten dönen çeviri sonucu
│   └── CeviriKaydi.cs             Geçmişteki bir kayıt (JSON'a yazılır)
└── Services/
    ├── ICeviriServisi.cs          Çeviri servisi arayüzü
    ├── CeviriServisi.cs           MyMemory API: HttpClient + async + JSON çözümleme
    ├── CeviriException.cs         Kullanıcıya gösterilecek, türlendirilmiş hata
    ├── Ayarlar.cs                 ayarlar.json okuma (e-posta, zaman aşımı)
    ├── GecmisServisi.cs           Geçmişi tutma, JSON kaydet/yükle, .txt dışa aktar
    └── SesliOkumaServisi.cs       Windows konuşma sentezi + MediaPlayer ile sesli okuma
```

**Nesne tabanlı tasarım:** Çeviri işlemi `CeviriServisi` sınıfında kapsüllenmiştir ve `ICeviriServisi` arayüzünü uygular; başka bir API'ye (ör. DeepL, Google) geçmek için yalnızca bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir. Form ağ, JSON veya dosya ayrıntılarını bilmez; geçmiş ve sesli okuma da ayrı servis sınıflarındadır.

## Ekran Görüntüleri

**Çeviri (İngilizce → Türkçe)**

![Çeviri](docs/01-ceviri.png)

**Çeviri geçmişi (farklı dil çiftleri)**

![Geçmiş](docs/02-gecmis.png)

**İnternet bağlantısı yokken** — uygulama kapanmaz, anlaşılır mesaj gösterir

![Bağlantı yok](docs/03-baglanti-yok.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory bir *çeviri belleği* servisidir; kısa ve yaygın cümlelerde çok iyi, uzun ve özel metinlerde makine çevirisine düşer ve kalite değişebilir.
- Tek istekte en fazla 500 bayt çevrilebilir; daha uzun metinlerin parçalara bölünmesi gerekir (otomatik bölme ileride eklenebilir).
- Anahtarsız günlük kota sınırlıdır; kota dolunca uygulama uyarı verir.
- Kaynak dili otomatik algılama yoktur, kaynak dil elle seçilir.
- Sesli okuma, Windows'ta kurulu konuşma seslerine bağlıdır (Türkçe için *Microsoft Tolga*). Eski `System.Speech` (SAPI) çoğu bilgisayarda Türkçe sesi görmediği için yeni Windows konuşma API'si kullanılmıştır; hedef dilin sesi yoksa varsayılan ses kullanılır (*Ayarlar → Saat ve dil → Konuşma → Ses ekle*).
- Çevrimdışı ekran görüntüsü, bağlantı yerel kapalı bir proxy üzerinden kesilerek alınmıştır (gerçek çevrimdışı durumla aynı hata yolu).

## Öğrenci

- **Ad Soyad:** Arda Yeşil
- **Öğrenci No:** 250542013

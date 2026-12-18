# Yıldırım Oto Galeri - Araç Stok ve Satış Takip Sistemi

BPR213 Görsel Programlama I dersi için C# ve Avalonia UI ile geliştirdiğim masaüstü uygulaması.

## Proje Hakkında

Küçük ve orta ölçekli oto galerilerin araç stoklarını tek ekrandan takip etmesi için hazırlandı. Galeri çalışanı yeni gelen aracı sisteme ekler, fiyat veya kilometre değişince günceller, satılan aracın durumunu "Satıldı" yapar ve stoktan çıkan aracı siler. Kâğıt veya Excel ile tutulan stok listelerinin yerine geçmesi amaçlandı.

### Temel Özellikler

- **Araç ekleme, listeleme, güncelleme ve silme:** Marka, seri, model, yıl, kilometre, yakıt, vites, kasa tipi, renk, fiyat ve durum bilgileri tutulur.
- **Detay görüntüleme:** Listeden bir araca tıklanınca tüm bilgileri altta ve formda görünür.
- **Araç resimleri:** Forma isteğe bağlı bir resim adresi (URL) girilir. Resim listede her aracın sağında küçük olarak görünür, tıklanınca büyük bir pencerede açılır. Adres JSON dosyasına ve Supabase'deki `ilan_fotograflari` tablosuna kaydedilir.
- **Arama:** Marka, seri veya modele göre anlık arama yapılır.
- **Durum filtresi:** Tümü / Sıfır / İkinci El / Satıldı.
- **Girdi doğrulama:** Hiçbir alan boş bırakılamaz. Marka, tanınan markalar listesinden biri olmalıdır (`Models/MarkaListesi.cs`), "11" veya "asdasd" gibi girişler reddedilir. Seri, seçilen markaya ait olmalıdır (örneğin Fiat için Egea, Doblo, 500); "Fiat Passat" gibi yanlış eşleşmeler reddedilir. Modelde sadece harf, rakam ve `. - + /` kabul edilir, model bir rakam (motor hacmi gibi) ya da en az iki kelime içermelidir, "aaaa" gibi tekrarlar reddedilir. Yıl 1950 ile gelecek yıl arasında, kilometre 0 ile 2.000.000 arasında, fiyat 10.000 TL ile 1.000.000.000 TL arasında olmalıdır. Sıfır araçların kilometresi 100'ü geçemez. Hatalı alan için anlaşılır bir mesaj gösterilir ve imleç o kutuya gider.
- **Silme onayı:** Silmeden önce ayrı bir onay penceresi açılır.
- **Seçim kontrolü:** Listeden araç seçilmeden "Seçiliyi Güncelle" ve "Seçiliyi Sil" butonları pasif kalır.
- **JSON ile kalıcı kayıt:** Her ekleme, güncelleme ve silmede veriler `araclar.json` dosyasına yazılır.
- **Supabase senkronizasyonu:** İnternet varsa kayıtlar Supabase'deki `ilanlar` tablosuyla da eşitlenir.

### Kısa Kullanım Örneği

1. Formda Marka: `Fiat`, Seri: `Egea`, Model: `1.6 MultiJet Urban Plus`, Yıl: `2021`, Kilometre: `85.000`, Fiyat: `925000` girip **+ Yeni Araç Ekle** butonuna basın.
2. Araç listenin en üstünde görünür, alttaki çubukta kaydın yapıldığı yazar.
3. Araca tıklayıp fiyatı değiştirin ve **Seçiliyi Güncelle** butonuna basın.
4. Üstteki arama kutusuna `egea` yazın veya filtreden **İkinci El** seçin. **Filtreyi Temizle** tüm kayıtları geri getirir.
5. Aracı seçip **Seçiliyi Sil** butonuna basın, onay penceresinde **Evet, Sil** deyin.

## Teknik Bilgiler

| | |
|---|---|
| .NET SDK | .NET 10 (`net10.0`) |
| Avalonia UI | 12.2.1 (`Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent2`, `Avalonia.Fonts.Inter`) |
| Ek paketler | `AvaloniaUI.DiagnosticsSupport` (sadece Debug modunda geliştirici araçları için) |
| Mimari | Code-behind: arayüz olayları doğrudan `MainWindow.axaml.cs` içinde |
| Veri | `System.Text.Json` ile JSON dosyası + `HttpClient` ile Supabase REST API |

### Önemli Dosyalar

| Dosya | Görevi |
|---|---|
| `IlkAvaloniaProjem/MainWindow.axaml` | Ana pencerenin tasarımı: form, araç listesi, arama/filtre alanı, geri bildirim çubuğu |
| `IlkAvaloniaProjem/MainWindow.axaml.cs` | Buton ve liste olayları, ekleme/güncelleme/silme, arama-filtreleme, girdi doğrulama, silme onay penceresi |
| `IlkAvaloniaProjem/Models/MarkaListesi.cs` | Kabul edilen markalar ve her markanın serileri. Marka ve seri doğrulamasında kullanılır |
| `IlkAvaloniaProjem/Models/Arac.cs` | Araç sınıfı. Alanlar `[JsonPropertyName]` ile hem JSON dosyasına hem Supabase kolonlarına eşlenir |
| `IlkAvaloniaProjem/ResimServisi.cs` | Resimleri internetten indirir ve bellekte saklar; aynı resim iki kez indirilmez |
| `IlkAvaloniaProjem/VeriServisi.cs` | JSON dosyasına okuma/yazma ve Supabase'e GET, POST, PATCH, DELETE istekleri |
| `IlkAvaloniaProjem/App.axaml(.cs)`, `Program.cs` | Uygulamanın başlangıcı ve tema ayarı |

### Veriler Nereye Kaydediliyor?

Kayıtlar proje klasöründeki `Veriler/araclar.json` dosyasına yazılır, yani kodun hemen yanında durur:

```
IlkAvaloniaProjem/Veriler/araclar.json
```

Uygulama `bin/Debug/net10.0` klasöründen çalıştığı için `VeriServisi.JsonDosyaYoluBul` metodu oradan yukarı çıkarak `.csproj` dosyasının bulunduğu proje klasörünü bulur. Proje klasörü bulunamazsa (örneğin uygulama tek başına başka bir bilgisayara kopyalandıysa) dosya uygulamanın yanına kaydedilir.

Ekleme, güncelleme ve silme işlemlerinin her birinde liste önce bu dosyaya yazılır, ardından Supabase'e gönderilir. Dosyaya yazılamazsa (örneğin dosya başka bir programda açıksa) alttaki çubukta kırmızı bir hata mesajı çıkar.

### Açılışta Veri Nasıl Yükleniyor?

1. `araclar.json` okunur ve liste hemen ekranda gösterilir. **Dosya yoksa veya okunamıyorsa uygulama boş listeyle başlar.**
2. Ardından Supabase'deki `ilanlar` tablosu çekilir. Bağlantı başarılıysa liste Supabase'deki güncel hâliyle değiştirilir ve `araclar.json` da bu hâle getirilir.
3. İnternet yokken eklenen kayıtlar sadece JSON'da durur. Bu kayıtlara geçici bir id (zaman damgası) verilir ve bağlantı geldiğinde açılışta Supabase'e gönderilir, böylece kaybolmazlar.
4. Supabase'e ulaşılamazsa uygulama "Çevrimdışı mod" mesajıyla sadece JSON'daki kayıtlarla çalışır.

> Sadece JSON tarafını test etmek için internet bağlantısını kapatıp uygulamayı açmanız yeterli.

## Çalıştırma Adımları

### Gerekenler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (".NET masaüstü geliştirme" iş yükü ile) veya JetBrains Rider veya VS Code (C# Dev Kit eklentisi ile)
- İsteğe bağlı: Avalonia eklentisi (XAML önizlemesi için)

### Visual Studio ile

1. Depoyu indirin veya klonlayın.
2. `IlkAvaloniaProjem/IlkAvaloniaProjem.csproj` dosyasını Visual Studio ile açın.
3. NuGet paketleri otomatik olarak yüklenir. Yüklenmezse projeye sağ tıklayıp **Restore NuGet Packages** seçin.
4. **F5** ile çalıştırın.

### Terminal ile

```bash
git clone https://github.com/yildirimonder437-source/yildirim-oto-galeri-avalonia1.git
cd yildirim-oto-galeri-avalonia1
dotnet restore IlkAvaloniaProjem/IlkAvaloniaProjem.csproj
dotnet run --project IlkAvaloniaProjem/IlkAvaloniaProjem.csproj
```

İlk açılışta `Veriler/araclar.json` dosyası yoksa uygulama boş listeyle başlar. İnternet varsa kayıtlar Supabase'den gelir. İlk ekleme veya senkronizasyonla birlikte dosya otomatik olarak oluşturulur.

## Sunum sonrası değişiklikler

17 Aralık 2026'daki sunumdan sonra uygulamanın kodunda değişiklik yapılmadı. Sunumdan sonra yalnızca bu README dosyasına "Sunum sonrası değişiklikler" bölümü eklendi.

Sunumdan önce, 15 Aralık 2026'da eklenen son özellikler:

- Kayıtlar `bin/Debug/net10.0` yerine proje klasöründeki `Veriler/araclar.json` dosyasına yazılıyor.
- Araçlara resim adresi (URL) eklenebiliyor; resim listede küçük gösteriliyor, tıklanınca büyük açılıyor.

## Geliştirici

Önder Yıldırım
İzmir Tınaztepe Üniversitesi, Bilgisayar Programcılığı

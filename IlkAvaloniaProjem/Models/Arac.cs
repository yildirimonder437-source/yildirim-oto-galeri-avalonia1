using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using Avalonia.Media.Imaging;
using IlkAvaloniaProjem.Services;

namespace IlkAvaloniaProjem.Models;

public class Arac
{
    private static readonly CultureInfo Tr = new("tr-TR");

    // Supabase'de int8. Buluta gidemeyen kayıtlar için yerelde geçici id verilir.
    [JsonPropertyName("id")]
    public long Id { get; set; }

    [JsonPropertyName("ilan_no")]
    public string? IlanNo { get; set; }

    [JsonPropertyName("marka")]
    public string Marka { get; set; } = string.Empty;

    [JsonPropertyName("seri")]
    public string? Seri { get; set; }

    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    [JsonPropertyName("yil")]
    public int Yil { get; set; }

    [JsonPropertyName("kilometre")]
    public int Kilometre { get; set; }

    [JsonPropertyName("yakit_tipi")]
    public string YakitTipi { get; set; } = "Dizel";

    [JsonPropertyName("vites_tipi")]
    public string VitesTipi { get; set; } = "Otomatik";

    [JsonPropertyName("kasa_tipi")]
    public string KasaTipi { get; set; } = "Sedan";

    [JsonPropertyName("renk")]
    public string Renk { get; set; } = "Beyaz";

    [JsonPropertyName("fiyat")]
    public decimal Fiyat { get; set; }

    // "Sıfır", "İkinci El" veya "Satıldı"
    [JsonPropertyName("arac_durumu")]
    public string Durum { get; set; } = "İkinci El";

    // Resmin internet adresi. JSON dosyasına yazılır; Supabase'de 'ilan_fotograflari' tablosunda tutulur.
    [JsonPropertyName("resim_url")]
    public string? ResimUrl { get; set; }

    // Aşağıdakiler sadece ekranda gösterim için, tabloya gönderilmez.

    [JsonIgnore]
    public string TamAd =>
        string.Join(" ", new[] { Marka, Seri, Model }.Where(s => !string.IsNullOrWhiteSpace(s)));

    [JsonIgnore]
    public string FiyatMetni => $"{Fiyat.ToString("N0", Tr)} ₺";

    [JsonIgnore]
    public string KilometreMetni => $"{Kilometre.ToString("N0", Tr)} km";

    [JsonIgnore]
    public bool SatildiMi => Durum == "Satıldı";

    // İndirilmiş resim (indirilmediyse null). Listede ve büyük resim penceresinde gösterilir.
    [JsonIgnore]
    public Bitmap? Resim => ResimServisi.Getir(ResimUrl);

    [JsonIgnore]
    public bool ResimVar => Resim != null;
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using IlkAvaloniaProjem.Models;

namespace IlkAvaloniaProjem.Services
{
    public class VeriServisi
    {
        // Kayıtların tutulduğu JSON dosyası: proje klasöründeki Veriler/araclar.json
        private readonly string _dosyaYolu = JsonDosyaYoluBul();

        // Uygulama bin/Debug/net10.0 klasöründen çalışır. Oradan yukarı çıkıp .csproj dosyasının
        // bulunduğu proje klasörünü buluruz; böylece kayıtlar kodun yanında, Veriler klasöründe durur.
        // Proje klasörü bulunamazsa (uygulama tek başına başka bir yere kopyalandıysa) exe'nin yanına kaydedilir.
        private static string JsonDosyaYoluBul()
        {
            try
            {
                var klasor = new DirectoryInfo(AppContext.BaseDirectory);
                while (klasor != null)
                {
                    if (klasor.GetFiles("*.csproj").Length > 0)
                    {
                        string veriKlasoru = Path.Combine(klasor.FullName, "Veriler");
                        Directory.CreateDirectory(veriKlasoru);
                        return Path.Combine(veriKlasoru, "araclar.json");
                    }
                    klasor = klasor.Parent;
                }
            }
            catch
            {
                // Klasör okunamazsa aşağıdaki varsayılan yol kullanılır
            }

            return Path.Combine(AppContext.BaseDirectory, "araclar.json");
        }

        // Doğrudan senin 'ilanlar' tablona bağlanır
        private const string SupabaseUrl = "https://eyvknyxqcmpqwhjypyzm.supabase.co/rest/v1/ilanlar";
        private const string FotografTabloUrl = "https://eyvknyxqcmpqwhjypyzm.supabase.co/rest/v1/ilan_fotograflari";
        private const string SupabaseKey = "sb_publishable_cWlTLlq52_mtdfcPIdlG3w_NfD-7dBe";

        private HttpClient HttpIstemcisiOlustur()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.Add("apikey", SupabaseKey);
            client.DefaultRequestHeaders.Add("Authorization", $"Bearer {SupabaseKey}");
            return client;
        }

        // 1. JSON DOSYASINDAN OKUMA
        public List<Arac> JsonYukle()
        {
            if (!File.Exists(_dosyaYolu))
                return new List<Arac>();

            try
            {
                string jsonMetni = File.ReadAllText(_dosyaYolu);
                return JsonSerializer.Deserialize<List<Arac>>(jsonMetni) ?? new List<Arac>();
            }
            catch
            {
                return new List<Arac>();
            }
        }

        // 2. JSON DOSYASINA YAZMA
        // Başarılıysa true döner. Türkçe karakterler dosyada okunabilir kalır (ı, ş, ğ...).
        public bool JsonKaydet(List<Arac> aracListesi)
        {
            try
            {
                var ayarlar = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string jsonMetni = JsonSerializer.Serialize(aracListesi, ayarlar);
                File.WriteAllText(_dosyaYolu, jsonMetni);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 3. SUPABASE 'ilanlar' TABLOSUNDAN VERİ ÇEKME (GET)
        public async Task<List<Arac>?> SupabaseVerileriGetirAsync()
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var yanit = await client.GetAsync($"{SupabaseUrl}?select=*&order=id.desc");
                if (!yanit.IsSuccessStatusCode) return null;

                string json = await yanit.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<Arac>>(json);
            }
            catch
            {
                return null;
            }
        }

        // 4. SUPABASE 'ilanlar' TABLOSUNA EKLEME (POST) - Eklenen kaydı ID'siyle geri döner
        public async Task<Arac?> SupabaseEkleAsync(Arac arac)
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                client.DefaultRequestHeaders.Add("Prefer", "return=representation");

                var gonderilecekVeri = new
                {
                    ilan_no = string.IsNullOrWhiteSpace(arac.IlanNo) ? $"ILN-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}" : arac.IlanNo,
                    marka = arac.Marka,
                    seri = arac.Seri ?? "",
                    model = arac.Model,
                    yil = arac.Yil,
                    kilometre = arac.Kilometre,
                    yakit_tipi = arac.YakitTipi,
                    vites_tipi = arac.VitesTipi,
                    kasa_tipi = arac.KasaTipi,
                    renk = arac.Renk,
                    fiyat = arac.Fiyat,
                    arac_durumu = arac.Durum
                };

                string json = JsonSerializer.Serialize(gonderilecekVeri);
                var icerik = new StringContent(json, Encoding.UTF8, "application/json");
                var yanit = await client.PostAsync(SupabaseUrl, icerik);

                if (yanit.IsSuccessStatusCode)
                {
                    string yanitJson = await yanit.Content.ReadAsStringAsync();
                    var eklenenler = JsonSerializer.Deserialize<List<Arac>>(yanitJson);
                    if (eklenenler != null && eklenenler.Count > 0)
                        return eklenenler[0];
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        // 5. SUPABASE 'ilanlar' TABLOSUNDA GÜNCELLEME (PATCH)
        public async Task<bool> SupabaseGuncelleAsync(Arac arac)
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var guncelVeri = new
                {
                    marka = arac.Marka,
                    seri = arac.Seri ?? "",
                    model = arac.Model,
                    yil = arac.Yil,
                    kilometre = arac.Kilometre,
                    yakit_tipi = arac.YakitTipi,
                    vites_tipi = arac.VitesTipi,
                    kasa_tipi = arac.KasaTipi,
                    renk = arac.Renk,
                    fiyat = arac.Fiyat,
                    arac_durumu = arac.Durum
                };

                string json = JsonSerializer.Serialize(guncelVeri);
                var icerik = new StringContent(json, Encoding.UTF8, "application/json");
                var istek = new HttpRequestMessage(new HttpMethod("PATCH"), $"{SupabaseUrl}?id=eq.{arac.Id}")
                {
                    Content = icerik
                };
                var yanit = await client.SendAsync(istek);
                return yanit.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 6. SUPABASE 'ilanlar' TABLOSUNDAN SİLME (DELETE)
        public async Task<bool> SupabaseSilAsync(long id)
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var yanit = await client.DeleteAsync($"{SupabaseUrl}?id=eq.{id}");
                return yanit.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 7. SUPABASE 'ilan_fotograflari' TABLOSUNDAN VİTRİN RESİMLERİNİ ÇEKME (GET)
        // Dönen sözlükte anahtar ilan id'si, değer resim adresidir.
        public async Task<Dictionary<long, string>?> SupabaseResimleriGetirAsync()
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var yanit = await client.GetAsync($"{FotografTabloUrl}?select=ilan_id,fotograf_url&vitrin_fotografi_mi=eq.true&order=id.asc");
                if (!yanit.IsSuccessStatusCode) return null;

                string json = await yanit.Content.ReadAsStringAsync();
                var kayitlar = JsonSerializer.Deserialize<List<FotografKaydi>>(json) ?? new List<FotografKaydi>();

                var sozluk = new Dictionary<long, string>();
                foreach (var kayit in kayitlar)
                {
                    if (!string.IsNullOrWhiteSpace(kayit.FotografUrl))
                        sozluk[kayit.IlanId] = kayit.FotografUrl;
                }
                return sozluk;
            }
            catch
            {
                return null;
            }
        }

        // 8. BİR İLANIN VİTRİN RESMİNİ KAYDETME
        // Önce eski vitrin resmi silinir, adres boş değilse yenisi eklenir.
        public async Task<bool> SupabaseResimKaydetAsync(long ilanId, string? resimUrl)
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var silYanit = await client.DeleteAsync($"{FotografTabloUrl}?ilan_id=eq.{ilanId}&vitrin_fotografi_mi=eq.true");
                if (!silYanit.IsSuccessStatusCode) return false;

                if (string.IsNullOrWhiteSpace(resimUrl))
                    return true;

                var veri = new { ilan_id = ilanId, fotograf_url = resimUrl, vitrin_fotografi_mi = true };
                var icerik = new StringContent(JsonSerializer.Serialize(veri), Encoding.UTF8, "application/json");
                var ekleYanit = await client.PostAsync(FotografTabloUrl, icerik);
                return ekleYanit.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 9. BİR İLANIN TÜM RESİMLERİNİ SİLME (ilan silinmeden önce çağrılır)
        public async Task<bool> SupabaseResimleriSilAsync(long ilanId)
        {
            try
            {
                using var client = HttpIstemcisiOlustur();
                var yanit = await client.DeleteAsync($"{FotografTabloUrl}?ilan_id=eq.{ilanId}");
                return yanit.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 'ilan_fotograflari' tablosundan okunan satır
        private class FotografKaydi
        {
            [JsonPropertyName("ilan_id")]
            public long IlanId { get; set; }

            [JsonPropertyName("fotograf_url")]
            public string? FotografUrl { get; set; }
        }
    }
}
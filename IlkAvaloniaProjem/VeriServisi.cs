using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using IlkAvaloniaProjem.Models;

namespace IlkAvaloniaProjem.Services
{
    public class VeriServisi
    {
        private readonly string _dosyaYolu = Path.Combine(AppContext.BaseDirectory, "araclar.json");

        // Doğrudan senin 'ilanlar' tablona bağlanır
        private const string SupabaseUrl = "https://eyvknyxqcmpqwhjypyzm.supabase.co/rest/v1/ilanlar";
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
    }
}
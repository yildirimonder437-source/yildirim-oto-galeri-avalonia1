using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;

namespace IlkAvaloniaProjem.Services
{
    // Araç resimlerini internetten indirir ve bellekte saklar.
    // Aynı resim ikinci kez istendiğinde tekrar indirilmez, bellekteki kopya kullanılır.
    public static class ResimServisi
    {
        private static readonly Dictionary<string, Bitmap> _resimler = new Dictionary<string, Bitmap>();
        private static readonly HashSet<string> _yuklenemeyenler = new HashSet<string>();

        private static readonly HttpClient _istemci = OlusturIstemci();

        private static HttpClient OlusturIstemci()
        {
            var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            // Bazı siteler tarayıcı bilgisi olmayan istekleri reddeder
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
            return client;
        }

        // Resim daha önce indirildiyse onu döner, indirilmediyse null döner
        public static Bitmap? Getir(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return null;

            return _resimler.TryGetValue(url, out var resim) ? resim : null;
        }

        // Listedeki resimlerden henüz indirilmemiş olanları aynı anda indirir
        public static async Task YukleAsync(IEnumerable<string?> adresler)
        {
            var indirilecekler = adresler
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .Select(u => u!)
                .Distinct()
                .Where(u => !_resimler.ContainsKey(u) && !_yuklenemeyenler.Contains(u))
                .ToList();

            var gorevler = indirilecekler.Select(IndirAsync).ToList();
            var sonuclar = await Task.WhenAll(gorevler);

            for (int i = 0; i < indirilecekler.Count; i++)
            {
                if (sonuclar[i] is Bitmap resim)
                    _resimler[indirilecekler[i]] = resim;
                else
                    _yuklenemeyenler.Add(indirilecekler[i]);
            }
        }

        private static async Task<Bitmap?> IndirAsync(string url)
        {
            try
            {
                byte[] veri = await _istemci.GetByteArrayAsync(url);
                using var akis = new MemoryStream(veri);
                return new Bitmap(akis);
            }
            catch
            {
                // Adres yanlışsa, internet yoksa veya dosya resim değilse null döner
                return null;
            }
        }
    }
}

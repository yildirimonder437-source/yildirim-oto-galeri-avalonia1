using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using IlkAvaloniaProjem.Models;
using IlkAvaloniaProjem.Services;

namespace IlkAvaloniaProjem
{
    public partial class MainWindow : Window
    {
        private readonly VeriServisi _veriServisi = new VeriServisi();
        private List<Arac> _tumAraclar = new List<Arac>();
        private Arac? _seciliArac = null;

        // Supabase'e gidemeyen kayıtlara zaman damgası (milisaniye) id olarak verilir.
        // Supabase'in verdiği id'ler bu sınırdan çok küçük olduğu için ikisi karışmaz.
        private const long GeciciIdSiniri = 1_000_000_000_000;

        public MainWindow()
        {
            InitializeComponent();
            VerileriBaslat();
        }

        private async void VerileriBaslat()
        {
            // Önce yerel JSON dosyasından yükle
            _tumAraclar = _veriServisi.JsonYukle();
            ListeyiYenile();
            MesajGoster("Supabase 'ilanlar' tablosundan araçlar çekiliyor...", false);

            // Supabase 'ilanlar' tablosundan güncel kayıtları çek
            var bulutListesi = await _veriServisi.SupabaseVerileriGetirAsync();
            if (bulutListesi != null)
            {
                // İnternet yokken eklenen kayıtlar sadece JSON'dadır, kaybolmamaları için önce Supabase'e gönderilir
                var bekleyenler = _tumAraclar.Where(a => a.Id >= GeciciIdSiniri).ToList();
                foreach (var arac in bekleyenler)
                {
                    var bulutKayit = await _veriServisi.SupabaseEkleAsync(arac);
                    if (bulutKayit != null)
                    {
                        bulutKayit.ResimUrl = arac.ResimUrl;
                        await _veriServisi.SupabaseResimKaydetAsync(bulutKayit.Id, arac.ResimUrl);
                    }
                    bulutListesi.Insert(0, bulutKayit ?? arac);
                }

                // Resim adresleri 'ilan_fotograflari' tablosundan gelir.
                // Bulutta resmi olmayan bir aracın JSON'da resmi varsa o korunur.
                var bulutResimleri = await _veriServisi.SupabaseResimleriGetirAsync() ?? new Dictionary<long, string>();
                foreach (var arac in bulutListesi)
                {
                    if (bulutResimleri.TryGetValue(arac.Id, out var url))
                        arac.ResimUrl = url;
                    else if (arac.ResimUrl == null)
                        arac.ResimUrl = _tumAraclar.FirstOrDefault(a => a.Id == arac.Id)?.ResimUrl;
                }

                _tumAraclar = bulutListesi;
                JsonaKaydet();
                ListeyiYenile();
                MesajGoster($"Supabase 'ilanlar' tablosundan {_tumAraclar.Count} araç yüklendi ve Veriler/araclar.json ile eşitlendi.", false);
            }
            else
            {
                MesajGoster($"Çevrimdışı mod: {_tumAraclar.Count} kayıt Veriler/araclar.json dosyasından yüklendi.", false);
            }

            await ResimleriYukleAsync();
        }

        // Listedeki araçların resimlerini indirir, bitince listeyi yeniden çizer
        private async System.Threading.Tasks.Task ResimleriYukleAsync()
        {
            await ResimServisi.YukleAsync(_tumAraclar.Select(a => a.ResimUrl));
            if (_seciliArac == null)
                ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            if (LstAraclar == null) return;

            string aranan = TxtArama.Text?.Trim().ToLower() ?? "";
            string seciliDurum = (CmbDurumFiltre.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Tümü";

            var filtrelenmisListe = _tumAraclar.Where(a =>
                (string.IsNullOrEmpty(aranan) ||
                 a.Marka.ToLower().Contains(aranan) ||
                 a.Model.ToLower().Contains(aranan) ||
                 (a.Seri != null && a.Seri.ToLower().Contains(aranan))) &&
                (seciliDurum == "Tümü" || string.Equals(a.Durum, seciliDurum, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            LstAraclar.ItemsSource = null;
            LstAraclar.ItemsSource = filtrelenmisListe;
            TxtToplamSayi.Text = $"Gösterilen: {filtrelenmisListe.Count} / Toplam: {_tumAraclar.Count}";
        }

        private bool FormuDogrula(out int yil, out int km, out decimal fiyat)
        {
            yil = 0;
            km = 0;
            fiyat = 0;
            var tr = CultureInfo.GetCultureInfo("tr-TR");

            // Baştaki/sondaki ve arka arkaya gelen boşluklar temizlenir
            string marka = BosluklariDuzelt(TxtMarka.Text);
            string seri = BosluklariDuzelt(TxtSeri.Text);
            string model = BosluklariDuzelt(TxtModel.Text);

            // Marka, tanınan markalar listesinden biri olmalı (Models/MarkaListesi.cs)
            if (marka.Length == 0)
                return Hata(TxtMarka, "Hata: Marka alanı boş bırakılamaz!");
            string? resmiMarka = MarkaListesi.MarkaBul(marka);
            if (resmiMarka == null)
                return Hata(TxtMarka, $"Hata: '{marka}' tanınan bir marka değil! Örn: Fiat, Renault, Toyota, BMW, Mercedes-Benz");

            // Seri, seçilen markanın serilerinden biri olmalı (Örn: Fiat için Egea, Doblo, 500...)
            if (seri.Length == 0)
                return Hata(TxtSeri, "Hata: Seri alanı boş bırakılamaz!");
            string? resmiSeri = MarkaListesi.SeriBul(resmiMarka, seri);
            if (resmiSeri == null)
                return Hata(TxtSeri, $"Hata: '{seri}' bir {resmiMarka} serisi değil! Örn: {MarkaListesi.OrnekSeriler(resmiMarka)}");

            // Model (motor/paket) çok çeşitli olduğu için listeyle değil kurallarla kontrol edilir
            if (model.Length == 0)
                return Hata(TxtModel, "Hata: Model alanı boş bırakılamaz!");
            string? modelHatasi = MetinKontrolEt(model);
            if (modelHatasi != null)
                return Hata(TxtModel, $"Hata: Model {modelHatasi}");

            // Temizlenmiş hâller forma geri yazılır, kayıt bu değerlerle yapılır ("bmw" -> "BMW")
            TxtMarka.Text = resmiMarka;
            TxtSeri.Text = resmiSeri;
            TxtModel.Text = model;

            if (string.IsNullOrWhiteSpace(TxtYil.Text))
                return Hata(TxtYil, "Hata: Model yılı boş bırakılamaz!");
            if (!int.TryParse(TxtYil.Text.Trim(), out yil) || yil < 1950 || yil > DateTime.Now.Year + 1)
                return Hata(TxtYil, $"Hata: Geçerli bir model yılı giriniz (1950 - {DateTime.Now.Year + 1})!");

            // "35000" ve "35.000" ikisi de kabul edilir
            if (string.IsNullOrWhiteSpace(TxtKm.Text))
                return Hata(TxtKm, "Hata: Kilometre boş bırakılamaz!");
            if (!int.TryParse(TxtKm.Text.Trim(), NumberStyles.AllowThousands, tr, out km) || km < 0 || km > 2_000_000)
                return Hata(TxtKm, "Hata: Kilometre 0 ile 2.000.000 arasında bir tam sayı olmalıdır!");

            if (string.IsNullOrWhiteSpace(TxtFiyat.Text))
                return Hata(TxtFiyat, "Hata: Satış fiyatı boş bırakılamaz!");
            if (!decimal.TryParse(TxtFiyat.Text.Trim(), NumberStyles.Number, tr, out fiyat) || fiyat < 10_000 || fiyat > 1_000_000_000)
                return Hata(TxtFiyat, "Hata: Fiyat 10.000 TL ile 1.000.000.000 TL arasında olmalıdır!");

            if (SeciliMetin(CmbYakit) == null || SeciliMetin(CmbVites) == null ||
                SeciliMetin(CmbKasa) == null || SeciliMetin(CmbRenk) == null || SeciliMetin(CmbDurum) == null)
            {
                MesajGoster("Hata: Yakıt, vites, kasa, renk ve durum seçimleri boş bırakılamaz!", true);
                return false;
            }

            // Resim adresi isteğe bağlıdır; yazıldıysa http:// veya https:// ile başlayan geçerli bir adres olmalı
            string resimUrl = TxtResimUrl.Text?.Trim() ?? "";
            if (resimUrl.Length > 0 &&
                !(Uri.TryCreate(resimUrl, UriKind.Absolute, out var adres) &&
                  (adres.Scheme == Uri.UriSchemeHttp || adres.Scheme == Uri.UriSchemeHttps)))
                return Hata(TxtResimUrl, "Hata: Resim adresi http:// veya https:// ile başlayan geçerli bir bağlantı olmalıdır!");

            if (SeciliMetin(CmbDurum) == "Sıfır" && km > 100)
                return Hata(TxtKm, "Hata: Sıfır araçların kilometresi 100'ü geçemez. Durumu 'İkinci El' seçin!");

            return true;
        }

        private static string BosluklariDuzelt(string? metin)
        {
            return string.Join(" ", (metin ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        // Model için anlamsız girişleri yakalar. Sorun yoksa null, varsa hata açıklaması döner.
        private static string? MetinKontrolEt(string metin)
        {
            // İzin verilenler: harf, rakam, boşluk ve . - + / (Örn: "1.6 TDI", "C-HR", "Civic 1.5 VTEC+")
            if (!metin.All(k => char.IsLetterOrDigit(k) || " .-+/".Contains(k)))
                return "sadece harf, rakam, boşluk ve . - + / karakterlerini içerebilir!";

            if (!metin.Any(char.IsLetterOrDigit))
                return "harf veya rakam içermelidir!";

            // "aaaa", "1111", "...." gibi aynı karakterin 3 kez üst üste yazılması anlamsız kabul edilir (0 hariç, örn: "2000")
            for (int i = 2; i < metin.Length; i++)
            {
                if (char.ToLower(metin[i]) == char.ToLower(metin[i - 1]) &&
                    char.ToLower(metin[i]) == char.ToLower(metin[i - 2]) && metin[i] != '0')
                    return "anlamsız görünüyor (aynı karakter üst üste 3 kez yazılamaz)!";
            }

            // Model, motor hacmi/kodu gibi bir rakam içermeli ya da en az iki kelime olmalı
            // Geçerli: "1.6 MultiJet Urban Plus", "3.0", "Long Range"   Geçersiz: "gre", "abc"
            bool rakamVar = metin.Any(char.IsDigit);
            bool ikiKelime = metin.Split(' ').Count(k => k.Count(char.IsLetter) >= 2) >= 2;
            if (!rakamVar && !ikiKelime)
                return "motor veya paket bilgisi içermelidir! Örn: 1.6 MultiJet Urban Plus, 1.5 TSI, Long Range";

            return null;
        }

        // Hata mesajını gösterir ve imleci hatalı kutuya taşır
        private bool Hata(TextBox kutu, string mesaj)
        {
            MesajGoster(mesaj, true);
            kutu.Focus();
            kutu.SelectAll();
            return false;
        }

        private static string? SeciliMetin(ComboBox cmb)
        {
            return (cmb.SelectedItem as ComboBoxItem)?.Content?.ToString();
        }

        // Formdaki değerleri araca aktarır (ekleme ve güncellemede ortak)
        private void FormuAracaAktar(Arac arac, int yil, int km, decimal fiyat)
        {
            arac.Marka = TxtMarka.Text!.Trim();
            arac.Seri = TxtSeri.Text!.Trim();
            arac.Model = TxtModel.Text!.Trim();
            arac.Yil = yil;
            arac.Kilometre = km;
            arac.Fiyat = fiyat;
            arac.YakitTipi = SeciliMetin(CmbYakit)!;
            arac.VitesTipi = SeciliMetin(CmbVites)!;
            arac.KasaTipi = SeciliMetin(CmbKasa)!;
            arac.Renk = SeciliMetin(CmbRenk)!;
            arac.Durum = SeciliMetin(CmbDurum)!;
            arac.ResimUrl = string.IsNullOrWhiteSpace(TxtResimUrl.Text) ? null : TxtResimUrl.Text.Trim();
        }

        // JSON'a yazamazsa kullanıcıya hata gösterir
        private bool JsonaKaydet()
        {
            if (_veriServisi.JsonKaydet(_tumAraclar))
                return true;

            MesajGoster("Hata: araclar.json dosyasına yazılamadı! Dosya başka bir programda açık olabilir.", true);
            return false;
        }

        // 1. EKLEME İŞLEMİ
        private async void BtnEkle_Click(object? sender, RoutedEventArgs e)
        {
            if (!FormuDogrula(out int yil, out int km, out decimal fiyat))
                return;

            var yeniArac = new Arac { Id = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() };
            FormuAracaAktar(yeniArac, yil, km, fiyat);

            var bulutKayit = await _veriServisi.SupabaseEkleAsync(yeniArac);
            if (bulutKayit != null)
            {
                bulutKayit.ResimUrl = yeniArac.ResimUrl;
                _tumAraclar.Insert(0, bulutKayit);
                ListeyiYenile();
                if (!JsonaKaydet()) return;
                FormuTemizle();
                await _veriServisi.SupabaseResimKaydetAsync(bulutKayit.Id, bulutKayit.ResimUrl);
                MesajGoster($"'{bulutKayit.Marka} {bulutKayit.Model}' Supabase 'ilanlar' tablosuna ve JSON'a kaydedildi.", false);
            }
            else
            {
                _tumAraclar.Insert(0, yeniArac);
                ListeyiYenile();
                if (!JsonaKaydet()) return;
                FormuTemizle();
                MesajGoster($"Supabase'e ulaşılamadı. '{yeniArac.Marka} {yeniArac.Model}' yerel JSON dosyasına kaydedildi, bağlantı gelince gönderilecek.", false);
            }

            await ResimleriYukleAsync();
        }

        // 2. GÜNCELLEME İŞLEMİ
        private async void BtnGuncelle_Click(object? sender, RoutedEventArgs e)
        {
            if (_seciliArac == null) return;

            if (!FormuDogrula(out int yil, out int km, out decimal fiyat))
                return;

            var guncellenecek = _tumAraclar.FirstOrDefault(a => a.Id == _seciliArac.Id);
            if (guncellenecek != null)
            {
                string? eskiResimUrl = guncellenecek.ResimUrl;
                FormuAracaAktar(guncellenecek, yil, km, fiyat);

                ListeyiYenile();
                if (!JsonaKaydet()) return;
                FormuTemizle();

                bool bulutOk = await _veriServisi.SupabaseGuncelleAsync(guncellenecek);
                if (bulutOk && guncellenecek.ResimUrl != eskiResimUrl)
                    bulutOk = await _veriServisi.SupabaseResimKaydetAsync(guncellenecek.Id, guncellenecek.ResimUrl);

                MesajGoster(bulutOk
                    ? "Araç bilgileri hem JSON hem Supabase 'ilanlar' tablosunda güncellendi."
                    : "Araç bilgileri yerel JSON üzerinde güncellendi.", false);

                await ResimleriYukleAsync();
            }
        }

        // 3. SİLME İŞLEMİ
        private async void BtnSil_Click(object? sender, RoutedEventArgs e)
        {
            // Silinecek kayıt onay penceresinden önce sabitlenir, böylece arada seçim değişse bile yanlış kayıt silinmez
            var secili = _seciliArac;
            if (secili == null) return;

            bool onaylandi = await OnayPenceresiGoster(
                $"{secili.Marka} {secili.Seri} {secili.Model} ({secili.Yil}, ID: {secili.Id}) aracını silmek istediğinize emin misiniz?");

            if (!onaylandi)
            {
                MesajGoster("Silme işlemi iptal edildi.", false);
                return;
            }

            // Ada göre değil, benzersiz Id'ye göre bulunur (benzer adlı iki araç karışmaz)
            var silinecek = _tumAraclar.FirstOrDefault(a => a.Id == secili.Id);
            if (silinecek != null)
            {
                string silinenAd = $"{silinecek.Marka} {silinecek.Model}";
                long silinenId = silinecek.Id;

                _tumAraclar.Remove(silinecek);
                ListeyiYenile();
                if (!JsonaKaydet()) return;
                FormuTemizle();

                // İlana bağlı resimler silinmeden ilan silinemez, bu yüzden önce resimler silinir
                await _veriServisi.SupabaseResimleriSilAsync(silinenId);
                bool bulutOk = await _veriServisi.SupabaseSilAsync(silinenId);
                MesajGoster(bulutOk
                    ? $"'{silinenAd}' kaydı hem JSON dosyasından hem Supabase'den silindi."
                    : $"'{silinenAd}' kaydı yerel JSON dosyasından silindi.", false);
            }
        }

        private void LstAraclar_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (LstAraclar.SelectedItem is Arac secilen)
            {
                _seciliArac = secilen;
                TxtMarka.Text = secilen.Marka;
                TxtSeri.Text = secilen.Seri;
                TxtModel.Text = secilen.Model;
                TxtYil.Text = secilen.Yil.ToString();
                TxtKm.Text = secilen.Kilometre.ToString();
                TxtFiyat.Text = secilen.Fiyat.ToString("0");
                TxtResimUrl.Text = secilen.ResimUrl;

                ComboBoxSec(CmbYakit, secilen.YakitTipi);
                ComboBoxSec(CmbVites, secilen.VitesTipi);
                ComboBoxSec(CmbKasa, secilen.KasaTipi);
                ComboBoxSec(CmbRenk, secilen.Renk);
                ComboBoxSec(CmbDurum, secilen.Durum);

                BtnGuncelle.IsEnabled = true;
                BtnSil.IsEnabled = true;

                TxtSeciliDetay.Text = $"SEÇİLİ ARAÇ DETAYI (ID: {secilen.Id}): {secilen.Marka} {secilen.Seri} {secilen.Model} | " +
                                      $"Yıl: {secilen.Yil} | KM: {secilen.Kilometre:N0} | Yakıt: {secilen.YakitTipi} | " +
                                      $"Vites: {secilen.VitesTipi} | Renk: {secilen.Renk} | Durum: {secilen.Durum} | Fiyat: {secilen.Fiyat:N0} ₺";
            }
            else
            {
                // Arama veya filtre değişince listedeki seçim kalkar; eski kayıt üzerinde işlem yapılmasın
                SecimiKaldir();
            }
        }

        private void SecimiKaldir()
        {
            _seciliArac = null;
            BtnGuncelle.IsEnabled = false;
            BtnSil.IsEnabled = false;
            TxtSeciliDetay.Text = "Henüz bir araç seçilmedi. Listeden bir araca tıklayarak detaylarını görebilirsiniz.";
        }

        private void TxtArama_TextChanged(object? sender, TextChangedEventArgs e)
        {
            ListeyiYenile();
        }

        private void CmbDurumFiltre_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            ListeyiYenile();
        }

        private void BtnFiltreTemizle_Click(object? sender, RoutedEventArgs e)
        {
            TxtArama.Text = "";
            CmbDurumFiltre.SelectedIndex = 0;
            ListeyiYenile();
            MesajGoster("Filtreler temizlendi, tüm araçlar listeleniyor.", false);
        }

        private void BtnTemizle_Click(object? sender, RoutedEventArgs e)
        {
            FormuTemizle();
            MesajGoster("Form temizlendi.", false);
        }

        private void FormuTemizle()
        {
            LstAraclar.SelectedItem = null;
            SecimiKaldir();
            TxtMarka.Text = "";
            TxtSeri.Text = "";
            TxtModel.Text = "";
            TxtYil.Text = "";
            TxtKm.Text = "";
            TxtFiyat.Text = "";
            TxtResimUrl.Text = "";
            CmbYakit.SelectedIndex = 0;
            CmbVites.SelectedIndex = 0;
            CmbKasa.SelectedIndex = 0;
            CmbRenk.SelectedIndex = 0;
            CmbDurum.SelectedIndex = 0;
        }

        private void ComboBoxSec(ComboBox cmb, string? deger)
        {
            if (string.IsNullOrWhiteSpace(deger)) return;

            foreach (var item in cmb.Items)
            {
                if (item is ComboBoxItem cbi && string.Equals(cbi.Content?.ToString(), deger, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedItem = cbi;
                    return;
                }
            }

            // Veritabanında listede olmayan bir değer varsa kaybolmasın diye listeye eklenir
            var yeni = new ComboBoxItem { Content = deger };
            cmb.Items.Add(yeni);
            cmb.SelectedItem = yeni;
        }

        // Listedeki küçük resme tıklanınca resmi büyük bir pencerede açar
        private async void Resim_PointerPressed(object? sender, PointerPressedEventArgs e)
        {
            if (sender is not Control kontrol || kontrol.DataContext is not Arac arac)
                return;

            var resim = arac.Resim;
            if (resim == null)
            {
                MesajGoster($"'{arac.Marka} {arac.Seri} {arac.Model}' için resim yok veya yüklenemedi.", true);
                return;
            }

            var pencere = new Window
            {
                Title = $"{arac.Marka} {arac.Seri} {arac.Model} ({arac.Yil})",
                Width = 960,
                Height = 640,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                Background = SolidColorBrush.Parse("#11111B"),
                Content = new Image
                {
                    Source = resim,
                    Stretch = Stretch.Uniform,
                    Margin = new Thickness(12)
                }
            };

            await pencere.ShowDialog(this);
        }

        private void MesajGoster(string mesaj, bool hataMi)
        {
            TxtDurumMesaji.Text = mesaj;
            TxtDurumMesaji.Foreground = hataMi
                ? SolidColorBrush.Parse("#F38BA8")
                : SolidColorBrush.Parse("#A6E3A1");
        }

        private async System.Threading.Tasks.Task<bool> OnayPenceresiGoster(string soru)
        {
            bool sonuc = false;
            var pencere = new Window
            {
                Title = "Silme Onayı",
                Width = 380,
                Height = 160,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                CanResize = false,
                Background = SolidColorBrush.Parse("#1E1E2E"),
                Foreground = SolidColorBrush.Parse("#CDD6F4")
            };

            var btnEvet = new Button { Content = "Evet, Sil", Background = SolidColorBrush.Parse("#F38BA8"), Foreground = Brushes.Black, Padding = new Thickness(15, 6) };
            var btnHayir = new Button { Content = "Vazgeç", Background = SolidColorBrush.Parse("#45475A"), Foreground = Brushes.White, Padding = new Thickness(15, 6) };

            btnEvet.Click += (_, _) => { sonuc = true; pencere.Close(); };
            btnHayir.Click += (_, _) => { sonuc = false; pencere.Close(); };

            pencere.Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 20,
                Children =
                {
                    new TextBlock { Text = soru, TextWrapping = TextWrapping.Wrap, FontSize = 14 },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 10,
                        Children = { btnHayir, btnEvet }
                    }
                }
            };

            await pencere.ShowDialog(this);
            return sonuc;
        }
    }
}
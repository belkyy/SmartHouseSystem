using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AkilliEvSistemi
{
    // ==========================================
    // 1. ARAYÜZLER (INTERFACES)
    // ==========================================

    public interface IAyarlanabilir
    {
        bool Ayarla(int deger);
    }

    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // 2. İster: Farklı otomasyon senaryolarını temsil eden interface
    public interface ISenaryo
    {
        string Ad { get; }
        void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi);
    }

    // ==========================================
    // 2. SERVİSLER (BİLDİRİM & DOSYA KAYIT)
    // ==========================================

    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // 9, 10 ve 11. İsterler: Dosya işlemlerini cihaz sınıflarından ayıran servis
    public class DosyaKayitServisi
    {
        private readonly string _dosyaYolu;

        public DosyaKayitServisi(string dosyaYolu = "islem_gecmisi.txt")
        {
            _dosyaYolu = dosyaYolu;
        }

        // 10. İster: Yeni kayıtlar mevcut dosyanın sonuna eklenir (append), önceki kayıtlar silinmez
        public void KayitEkle(string islemAciklamasi)
        {
            try
            {
                string logSatiri = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {islemAciklamasi}";
                File.AppendAllText(_dosyaYolu, logSatiri + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Dosya yazma hatası: {ex.Message}");
            }
        }

        // 12. İster: Geçmiş kayıtları okuma ve ekrana yazdırma
        public void GecmisiGoster()
        {
            if (!File.Exists(_dosyaYolu))
            {
                Console.WriteLine("Henüz kaydedilmiş bir işlem geçmişi bulunmamaktadır.");
                return;
            }

            string[] satirlar = File.ReadAllLines(_dosyaYolu);
            if (satirlar.Length == 0)
            {
                Console.WriteLine("İşlem geçmişi dosyası boş.");
                return;
            }

            Console.WriteLine("=== İŞLEM GEÇMİŞİ ===");
            foreach (var satir in satirlar)
            {
                Console.WriteLine(satir);
            }
        }
    }

    // ==========================================
    // 3. CİHAZ HİYERARŞİSİ
    // ==========================================

    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
        }

        public void Kapat()
        {
            AcikMi = false;
        }

        public abstract string BilgiGetir();
    }

    public class Lamba : Cihaz, IAyarlanabilir
    {
        public int Parlaklik { get; private set; }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            Parlaklik = 50;
        }

        public bool Ayarla(int deger)
        {
            if (deger >= 1 && deger <= 100)
            {
                Parlaklik = deger;
                return true;
            }
            return false;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[Lamba] ID: {Kimlik} | Ad: {Ad} | Durum: {durum} | Parlaklık: %{Parlaklik}";
        }
    }

    public class Klima : Cihaz, IAyarlanabilir
    {
        public int HedefSicaklik { get; private set; }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            HedefSicaklik = 24;
        }

        public bool Ayarla(int deger)
        {
            if (deger >= 16 && deger <= 30)
            {
                HedefSicaklik = deger;
                return true;
            }
            return false;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[Klima] ID: {Kimlik} | Ad: {Ad} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık (Aktif)" : "Kapalı (Devre Dışı)";
            return $"[Güvenlik Sistemi] ID: {Kimlik} | Ad: {Ad} | Durum: {durum}";
        }
    }

    // ==========================================
    // 4. OTOMASYON SENARYOLARI (ISenaryo)
    // ==========================================

    // 3 ve 4. İster: Evden Çıkış Senaryosu
    public class EvdenCikisSenaryosu : ISenaryo
    {
        public string Ad => "Evden Çıkış Senaryosu";

        public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba || cihaz is Klima)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }

            bildirimServisi.BildirimGonder($"{Ad} uygulandı: Tüm lambalar ve klimalar kapatıldı, güvenlik sistemi açıldı.");
        }
    }

    // 3 ve 5. İster: Gece Senaryosu (Farklı cihaz davranışı: lambalar kapanır, klima 22°C uyku moduna alınır, güvenlik açılır)
    public class GeceSenaryosu : ISenaryo
    {
        public string Ad => "Gece Senaryosu";

        public void Calistir(List<Cihaz> cihazlar, IBildirimServisi bildirimServisi)
        {
            foreach (var cihaz in cihazlar)
            {
                if (cihaz is Lamba)
                {
                    cihaz.Kapat();
                }
                else if (cihaz is Klima klima)
                {
                    klima.Ac();
                    klima.Ayarla(22);
                }
                else if (cihaz is GuvenlikSistemi)
                {
                    cihaz.Ac();
                }
            }

            bildirimServisi.BildirimGonder($"{Ad} uygulandı: Lambalar kapatıldı, klimalar 22 °C gece moduna alındı, güvenlik sistemi açıldı.");
        }
    }

    // ==========================================
    // 5. CİHAZ YÖNETİCİSİ
    // ==========================================

    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;
        private readonly DosyaKayitServisi _dosyaKayitServisi;

        public CihazYoneticisi(IBildirimServisi bildirimServisi, DosyaKayitServisi dosyaKayitServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _dosyaKayitServisi = dosyaKayitServisi ?? throw new ArgumentNullException(nameof(dosyaKayitServisi));
            _cihazlar = new List<Cihaz>();
        }

        public Cihaz CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        public void CihazEkle(Cihaz yeniCihaz, bool logla = true)
        {
            if (yeniCihaz == null) return;

            _cihazlar.Add(yeniCihaz);
            if (logla)
            {
                string mesaj = $"Cihaz Ekleme: {yeniCihaz.Ad} (ID: {yeniCihaz.Kimlik}) sisteme eklendi.";
                _bildirimServisi.BildirimGonder(mesaj);
                _dosyaKayitServisi.KayitEkle(mesaj);
            }
        }

        public void CihazlariListele()
        {
            if (_cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (var cihaz in _cihazlar)
            {
                Console.WriteLine(cihaz.BilgiGetir());
            }
        }

        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Ac();
            string mesaj = $"Cihaz Açma: {cihaz.Ad} açıldı.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
        }

        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Kapat();
            string mesaj = $"Cihaz Kapatma: {cihaz.Ad} kapatıldı.";
            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
        }

        public void CihazAyarla(int kimlik, int yeniDeger)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"Bilgi: '{cihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Uyarı: '{cihaz.Ad}' kapalı durumda. Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            bool basariliMi = ayarlanabilirCihaz.Ayarla(yeniDeger);
            if (!basariliMi)
            {
                if (cihaz is Lamba)
                    Console.WriteLine("Hata: Parlaklık 1 ile 100 arasında olmalıdır. Mevcut değer korundu.");
                else if (cihaz is Klima)
                    Console.WriteLine("Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır. Mevcut değer korundu.");
                return;
            }

            string mesaj = cihaz is Lamba
                ? $"Cihaz Ayarlama: {cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı."
                : $"Cihaz Ayarlama: {cihaz.Ad} {yeniDeger} °C olarak ayarlandı.";

            _bildirimServisi.BildirimGonder(mesaj);
            _dosyaKayitServisi.KayitEkle(mesaj);
        }

        // 6. İster: Senaryoları somut sınıf bilmeden ISenaryo interface'i üzerinden çalıştırır
        public void SenaryoCalistir(ISenaryo senaryo)
        {
            if (senaryo == null) return;

            senaryo.Calistir(_cihazlar, _bildirimServisi);
            _dosyaKayitServisi.KayitEkle($"Senaryo Çalıştırma: {senaryo.Ad} çalıştırıldı.");
        }

        public void IslemGecmisiniGoster()
        {
            _dosyaKayitServisi.GecmisiGoster();
        }
    }

    // ==========================================
    // 6. PROGRAM (Final Menü Yönetimi)
    // ==========================================

    class Program
    {
        static void Main(string[] args)
        {
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            DosyaKayitServisi dosyaKayitServisi = new DosyaKayitServisi("islem_gecmisi.txt");
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi, dosyaKayitServisi);

            // Mevcut senaryolar listesi (Polymorphism ile ISenaryo üzerinden yönetilir)
            List<ISenaryo> senaryolar = new List<ISenaryo>
            {
                new EvdenCikisSenaryosu(),
                new GeceSenaryosu()
            };

            int sayacId = 1;

            // Varsayılan cihazlar (Başlangıç log kirliliği olmaması için logla: false verilebilir veya true bırakılabilir)
            yonetici.CihazEkle(new Lamba(sayacId++, "Salon Lambası"), logla: false);
            yonetici.CihazEkle(new Klima(sayacId++, "Salon Kliması"), logla: false);
            yonetici.CihazEkle(new GuvenlikSistemi(sayacId++, "Güvenlik Sistemi"), logla: false);

            // 15. İster: Final sürüm menüsü
            while (true)
            {
                Console.WriteLine("\n=== AKILLI EV KONTROL PANELİ ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
                Console.WriteLine("6 - Senaryo Çalıştır");
                Console.WriteLine("7 - İşlem Geçmişini Göster");
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        yonetici.CihazlariListele();
                        break;

                    case "2":
                        Console.WriteLine("Cihaz Türü Seçin (1: Lamba, 2: Klima, 3: Güvenlik Sistemi): ");
                        string tur = Console.ReadLine();
                        Console.Write("Cihaz Adı: ");
                        string ad = Console.ReadLine();

                        if (tur == "1")
                            yonetici.CihazEkle(new Lamba(sayacId++, ad));
                        else if (tur == "2")
                            yonetici.CihazEkle(new Klima(sayacId++, ad));
                        else if (tur == "3")
                            yonetici.CihazEkle(new GuvenlikSistemi(sayacId++, ad));
                        else
                            Console.WriteLine("Geçersiz cihaz türü!");
                        break;

                    case "3":
                        Console.Write("Açılacak cihaz kimliği (ID): ");
                        if (int.TryParse(Console.ReadLine(), out int acId))
                            yonetici.CihazAc(acId);
                        else
                            Console.WriteLine("Geçersiz kimlik formatı!");
                        break;

                    case "4":
                        Console.Write("Kapatılacak cihaz kimliği (ID): ");
                        if (int.TryParse(Console.ReadLine(), out int kapatId))
                            yonetici.CihazKapat(kapatId);
                        else
                            Console.WriteLine("Geçersiz kimlik formatı!");
                        break;

                    case "5":
                        Console.Write("Ayarlanacak cihaz kimliği (ID): ");
                        if (!int.TryParse(Console.ReadLine(), out int ayarId))
                        {
                            Console.WriteLine("Geçersiz kimlik formatı!");
                            break;
                        }

                        Cihaz hedefCihaz = yonetici.CihazBul(ayarId);
                        if (hedefCihaz == null)
                        {
                            Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                            break;
                        }
                        if (hedefCihaz is not IAyarlanabilir)
                        {
                            Console.WriteLine($"Bilgi: '{hedefCihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                            break;
                        }
                        if (!hedefCihaz.AcikMi)
                        {
                            Console.WriteLine($"Uyarı: '{hedefCihaz.Ad}' kapalı durumda. Önce cihazı açmalısınız.");
                            break;
                        }

                        if (hedefCihaz is Lamba)
                            Console.Write("Yeni parlaklık değeri (1 - 100): ");
                        else if (hedefCihaz is Klima)
                            Console.Write("Yeni hedef sıcaklık değeri (16 - 30 °C): ");

                        if (int.TryParse(Console.ReadLine(), out int yeniDeger))
                            yonetici.CihazAyarla(ayarId, yeniDeger);
                        else
                            Console.WriteLine("Hata: Lütfen geçerli bir sayı giriniz.");
                        break;

                    case "6":
                        Console.WriteLine("--- Mevcut Senaryolar ---");
                        for (int i = 0; i < senaryolar.Count; i++)
                        {
                            Console.WriteLine($"{i + 1} - {senaryolar[i].Ad}");
                        }
                        Console.Write("Çalıştırmak istediğiniz senaryoyu seçin: ");
                        if (int.TryParse(Console.ReadLine(), out int senaryoSecim) &&
                            senaryoSecim >= 1 && senaryoSecim <= senaryolar.Count)
                        {
                            yonetici.SenaryoCalistir(senaryolar[senaryoSecim - 1]);
                        }
                        else
                        {
                            Console.WriteLine("Geçersiz senaryo seçimi!");
                        }
                        break;

                    case "7":
                        yonetici.IslemGecmisiniGoster();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız!");
                        break;
                }
            }
        }
    }
}
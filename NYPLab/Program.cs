using System;
using System.Collections.Generic;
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

    // 2. İster: Bildirim gönderme davranışını temsil eden interface
    public interface IBildirimServisi
    {
        void BildirimGonder(string mesaj);
    }

    // ==========================================
    // 2. BİLDİRİM SERVİSLERİ
    // ==========================================

    // 3. İster: Bildirimleri ekrana yazdıran servis
    public class KonsolBildirimServisi : IBildirimServisi
    {
        public void BildirimGonder(string mesaj)
        {
            Console.WriteLine($"[BİLDİRİM] {mesaj}");
        }
    }

    // ==========================================
    // 3. CİHAZ HİYERARŞİSİ (Sadece kendi durumunu yönetir)
    // ==========================================

    // 8. İster: Cihaz sınıfları bildirim gönderme veya konsol çıktısı ile ilgilenmez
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
    // 4. CİHAZ YÖNETİCİSİ (İş Mantığı ve Yönetim)
    // ==========================================

    // 4., 5., 6. ve 10. İsterler: Cihaz yönetimi ve bağımlılık enjeksiyonu
    public class CihazYoneticisi
    {
        private readonly List<Cihaz> _cihazlar;
        private readonly IBildirimServisi _bildirimServisi;

        // 6. İster: Bildirim servisi içeride new'lenmez, constructor üzerinden alınır
        public CihazYoneticisi(IBildirimServisi bildirimServisi)
        {
            _bildirimServisi = bildirimServisi ?? throw new ArgumentNullException(nameof(bildirimServisi));
            _cihazlar = new List<Cihaz>();
        }

        // 5. İster: Cihaz bulma
        public Cihaz CihazBul(int kimlik)
        {
            return _cihazlar.FirstOrDefault(c => c.Kimlik == kimlik);
        }

        // 5. ve 7. İster: Cihaz ekleme ve başarılı işlem sonrası bildirim
        public void CihazEkle(Cihaz yeniCihaz)
        {
            if (yeniCihaz == null) return;

            _cihazlar.Add(yeniCihaz);
            _bildirimServisi.BildirimGonder($"{yeniCihaz.Ad} eklendi.");
        }

        // 5. İster: Cihazları listeleme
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

        // 5., 7. ve 9. İster: Cihaz açma
        public void CihazAc(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Ac();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} açıldı.");
        }

        // 5., 7. ve 9. İster: Cihaz kapatma
        public void CihazKapat(int kimlik)
        {
            Cihaz cihaz = CihazBul(kimlik);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı.");
                return;
            }

            cihaz.Kapat();
            _bildirimServisi.BildirimGonder($"{cihaz.Ad} kapatıldı.");
        }

        // 5., 7. ve 9. İster: Cihaz ayarlama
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

            // Ayarlama başarılıysa cihaza uygun bildirim gönderilir
            if (cihaz is Lamba)
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} parlaklığı %{yeniDeger} olarak ayarlandı.");
            }
            else if (cihaz is Klima)
            {
                _bildirimServisi.BildirimGonder($"{cihaz.Ad} {yeniDeger} dereceye ayarlandı.");
            }
        }
    }

    // ==========================================
    // 5. PROGRAM (Sadece Menü Yönetimi)
    // ==========================================

    class Program
    {
        static void Main(string[] args)
        {
            // Bağımlılık oluşturulup CihazYoneticisi'ne enjekte edilir
            IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
            CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);

            int sayacId = 1;

            // Başlangıç örnek cihazları
            yonetici.CihazEkle(new Lamba(sayacId++, "Salon Lambası"));
            yonetici.CihazEkle(new Klima(sayacId++, "Salon Kliması"));
            yonetici.CihazEkle(new GuvenlikSistemi(sayacId++, "Güvenlik Sistemi"));

            while (true)
            {
                Console.WriteLine("\n=== AKILLI EV KONTROL PANELİ ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla");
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

                        // Kullanıcıya doğru aralığı gösterebilmek için cihaz türünü kontrol et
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
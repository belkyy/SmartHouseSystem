using System;
using System.Collections.Generic;
using System.Linq;

namespace AkilliEvSistemi
{
    // 7. İster: Lamba ve klimanın ortak arayüzü
    public interface IAyarlanabilir
    {
        void Ayarla(int deger);
    }

    // 2. İster: Soyut (abstract) Cihaz temel sınıfı
    public abstract class Cihaz
    {
        public int Kimlik { get; set; }
        public string Ad { get; set; }
        public bool AcikMi { get; private set; }

        // 4. İster: Yeni oluşturulan bütün cihazlar kapalı başlamalıdır
        protected Cihaz(int kimlik, string ad)
        {
            Kimlik = kimlik;
            Ad = ad;
            AcikMi = false;
        }

        public void Ac()
        {
            AcikMi = true;
            Console.WriteLine($"{Ad} açıldı.");
        }

        public void Kapat()
        {
            AcikMi = false;
            Console.WriteLine($"{Ad} kapatıldı.");
        }

        // 11. İster: Listeleme için alt sınıfların ezeceği (override) metot
        public abstract string BilgiGetir();
    }

    // 3. ve 5. İster: Lamba sınıfı (Cihaz'dan türer, IAyarlanabilir uygular)
    public class Lamba : Cihaz, IAyarlanabilir
    {
        private int _parlaklik;

        public int Parlaklik
        {
            get => _parlaklik;
            private set
            {
                // 5. ve 10. İster: Yalnızca 1-100 arası değerler kabul edilir, geçersizse mevcut değer korunur
                if (value >= 1 && value <= 100)
                {
                    _parlaklik = value;
                    Console.WriteLine($"{Ad} parlaklığı %{_parlaklik} olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine($"Hata: Parlaklık 1 ile 100 arasında olmalıdır! Mevcut değer (%{_parlaklik}) korundu.");
                }
            }
        }

        public Lamba(int kimlik, string ad) : base(kimlik, ad)
        {
            // 5. İster: Başlangıç değeri %50 olmalıdır
            _parlaklik = 50;
        }

        public void Ayarla(int deger)
        {
            Parlaklik = deger;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[Lamba] ID: {Kimlik} | Ad: {Ad} | Durum: {durum} | Parlaklık: %{Parlaklik}";
        }
    }

    // 3. ve 6. İster: Klima sınıfı (Cihaz'dan türer, IAyarlanabilir uygular)
    public class Klima : Cihaz, IAyarlanabilir
    {
        private int _hedefSicaklik;

        public int HedefSicaklik
        {
            get => _hedefSicaklik;
            private set
            {
                // 6. ve 10. İster: Yalnızca 16-30 °C arası değerler kabul edilir, geçersizse mevcut değer korunur
                if (value >= 16 && value <= 30)
                {
                    _hedefSicaklik = value;
                    Console.WriteLine($"{Ad} hedef sıcaklığı {_hedefSicaklik} °C olarak ayarlandı.");
                }
                else
                {
                    Console.WriteLine($"Hata: Sıcaklık 16 ile 30 °C arasında olmalıdır! Mevcut değer ({_hedefSicaklik} °C) korundu.");
                }
            }
        }

        public Klima(int kimlik, string ad) : base(kimlik, ad)
        {
            // 6. İster: Başlangıç değeri 24 °C olmalıdır
            _hedefSicaklik = 24;
        }

        public void Ayarla(int deger)
        {
            HedefSicaklik = deger;
        }

        public override string BilgiGetir()
        {
            string durum = AcikMi ? "Açık" : "Kapalı";
            return $"[Klima] ID: {Kimlik} | Ad: {Ad} | Durum: {durum} | Hedef Sıcaklık: {HedefSicaklik} °C";
        }
    }

    // 3. ve 7. İster: GuvenlikSistemi sınıfı (IAyarlanabilir kullanmaz!)
    public class GuvenlikSistemi : Cihaz
    {
        public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad)
        {
        }

        public override string BilgiGetir()
        {
            // 11. İster: Güvenlik sistemi için açık/kapalı durumu gösterilmelidir
            string durum = AcikMi ? "Açık (Aktif)" : "Kapalı (Devre Dışı)";
            return $"[Güvenlik Sistemi] ID: {Kimlik} | Ad: {Ad} | Durum: {durum}";
        }
    }

    class Program
    {
        static List<Cihaz> cihazlar = new List<Cihaz>();
        static int sayacId = 1;

        static void Main(string[] args)
        {
            // Test kolaylığı için başlangıçta örnek cihazlar ekleyebilir veya boş bırakabilirsiniz
            cihazlar.Add(new Lamba(sayacId++, "Salon Lambası"));
            cihazlar.Add(new Klima(sayacId++, "Oturma Odası Kliması"));
            cihazlar.Add(new GuvenlikSistemi(sayacId++, "Ana Kapı Alarmı"));

            while (true)
            {
                Console.WriteLine("\n=== AKILLI EV KONTROL PANELİ ===");
                Console.WriteLine("1 - Cihazları Listele");
                Console.WriteLine("2 - Cihaz Ekle");
                Console.WriteLine("3 - Cihaz Aç");
                Console.WriteLine("4 - Cihaz Kapat");
                Console.WriteLine("5 - Cihaz Ayarla"); // 8. İster
                Console.WriteLine("0 - Çıkış");
                Console.Write("Seçiminiz: ");

                string secim = Console.ReadLine();
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        CihazlariListele();
                        break;
                    case "2":
                        CihazEkle();
                        break;
                    case "3":
                        CihazAcKapat(true);
                        break;
                    case "4":
                        CihazAcKapat(false);
                        break;
                    case "5":
                        CihazAyarla();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Geçersiz seçim yaptınız!");
                        break;
                }
            }
        }

        static void CihazlariListele()
        {
            if (cihazlar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı cihaz bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- Kayıtlı Cihazlar ---");
            foreach (var cihaz in cihazlar)
            {
                // 11. İster: Her cihaz kendi türüne göre bilgi döndürür (Polimorfizm)
                Console.WriteLine(cihaz.BilgiGetir());
            }
        }

        static void CihazEkle()
        {
            Console.WriteLine("Eklenecek Cihaz Türünü Seçin:");
            Console.WriteLine("1 - Lamba");
            Console.WriteLine("2 - Klima");
            Console.WriteLine("3 - Güvenlik Sistemi");
            Console.Write("Tür: ");
            string tur = Console.ReadLine();

            Console.Write("Cihaz Adı: ");
            string ad = Console.ReadLine();

            switch (tur)
            {
                case "1":
                    cihazlar.Add(new Lamba(sayacId++, ad));
                    Console.WriteLine("Lamba başarıyla eklendi.");
                    break;
                case "2":
                    cihazlar.Add(new Klima(sayacId++, ad));
                    Console.WriteLine("Klima başarıyla eklendi.");
                    break;
                case "3":
                    cihazlar.Add(new GuvenlikSistemi(sayacId++, ad));
                    Console.WriteLine("Güvenlik sistemi başarıyla eklendi.");
                    break;
                default:
                    Console.WriteLine("Geçersiz cihaz türü!");
                    break;
            }
        }

        static void CihazAcKapat(bool acilsinMi)
        {
            Console.Write("İşlem yapılacak cihaz kimliğini (ID) girin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Geçersiz kimlik formatı!");
                return;
            }

            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == id);
            if (cihaz == null)
            {
                Console.WriteLine("Belirtilen kimliğe sahip cihaz bulunamadı!");
                return;
            }

            if (acilsinMi)
                cihaz.Ac();
            else
                cihaz.Kapat();
        }

        // 9. İster: Cihaz ayarlama işlemi
        static void CihazAyarla()
        {
            // Önce cihaz kimliği alınmalıdır
            Console.Write("Ayarlanacak cihazın kimliğini (ID) girin: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Geçersiz kimlik formatı!");
                return;
            }

            // Cihaz bulunamazsa kullanıcı bilgilendirilmelidir
            Cihaz cihaz = cihazlar.FirstOrDefault(c => c.Kimlik == id);
            if (cihaz == null)
            {
                Console.WriteLine("Hata: Belirtilen kimliğe sahip cihaz bulunamadı!");
                return;
            }

            // Güvenlik sistemi seçildiğinde cihazın ayarlanabilir olmadığı belirtilmelidir
            if (cihaz is not IAyarlanabilir ayarlanabilirCihaz)
            {
                Console.WriteLine($"Bilgi: '{cihaz.Ad}' ayarlanabilir bir cihaz değildir.");
                return;
            }

            // Kapalı bir lamba veya klima ayarlanamamalıdır
            if (!cihaz.AcikMi)
            {
                Console.WriteLine($"Uyarı: '{cihaz.Ad}' şu anda kapalı! Ayar yapabilmek için önce cihazı açmalısınız.");
                return;
            }

            // Lamba seçildiğinde parlaklık, Klima seçildiğinde hedef sıcaklık değiştirilmelidir
            if (cihaz is Lamba)
            {
                Console.Write("Yeni parlaklık değerini girin (1 - 100): ");
            }
            else if (cihaz is Klima)
            {
                Console.Write("Yeni hedef sıcaklık değerini girin (16 - 30 °C): ");
            }

            if (int.TryParse(Console.ReadLine(), out int yeniDeger))
            {
                ayarlanabilirCihaz.Ayarla(yeniDeger);
            }
            else
            {
                Console.WriteLine("Hata: Lütfen geçerli bir sayı giriniz. Mevcut değer korundu.");
            }
        }
    }
}
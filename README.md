# Akıllı Ev Simülatörü (Nesne Yönelimli Programlama Lab)

C# ile Nesne Yönelimli Programlama (OOP) ilkeleri ve SOLID tasarım prensipleri uygulanarak haftalık adımlarla geliştirilen konsol tabanlı akıllı ev cihaz yönetim sistemidir.

---

## Hafta 2 — Kalıtım, Soyutlama, Kapsülleme ve Arayüzler

Bu aşamada temel cihaz yönetimi genişletilerek cihaz türlerine özgü davranışlar ve güvenlik kuralları nesne yönelimli yapıyla kurgulanmıştır:

* **Soyut Temel Sınıf (`Cihaz`):** Tüm cihazların ortak özellikleri (`Kimlik`, `Ad`, `AcikMi`) ve temel işlemleri (`Ac()`, `Kapat()`) soyut (`abstract`) bir temel sınıfta toplanmış, yeni eklenen tüm cihazların kapalı başlaması sağlanmıştır.
* **Kalıtım (Inheritance):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları `Cihaz` sınıfından türetilmiştir.
* **Kapsülleme ve Doğrulama (Encapsulation):**
  * **Lamba:** Varsayılan parlaklık `%50` olarak belirlenmiş, yalnızca `1 - 100` aralığındaki değerler kabul edilmiştir.
  * **Klima:** Varsayılan hedef sıcaklık `24 °C` olarak belirlenmiş, yalnızca `16 - 30 °C` aralığındaki değerler kabul edilmiştir.
  * Geçersiz bir değer girildiğinde veya cihaz kapatılıp tekrar açıldığında mevcut geçerli ayar korunmuştur.
* **Arayüz Kullanımı (`IAyarlanabilir`):** Yalnızca ayarlanabilir cihazlar (`Lamba` ve `Klima`) bu arayüzü uygulamış; `GuvenlikSistemi` yalnızca açılıp kapatılabilen bir cihaz olarak ayrıştırılmıştır.

---

## Hafta 3 — Bildirim Sistemi ve Mimari Sorular

Bu aşamada cihaz yönetimi ile bildirim gönderme sorumlulukları birbirinden ayrılmış ve gevşek bağlı (loosely coupled) bir yapı oluşturulmuştur.

### 1. CihazYoneticisi neden oluşturuldu?
Cihaz listesini tutma, cihaz arama, ekleme, açma, kapatma ve ayarlama gibi iş mantığı (yönetim) işlemlerini kullanıcı arayüzünden (`Program` sınıfındaki menü kodlarından) ayırmak ve tek bir merkezden yönetmek için oluşturulmuştur.

### 2. CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
Sistemi tek bir bildirim yöntemine (konsola yazdırmaya) bağımlı kılmamak için `CihazYoneticisi`, somut bir sınıf yerine `IBildirimServisi` arayüzüne (interface) bağlanmıştır. Bu sayede ileride SMS, e-posta veya mobil bildirim gibi yeni yöntemler eklendiğinde `CihazYoneticisi` sınıfında hiçbir değişiklik yapmaya gerek kalmaz.

### 3. Bildirim servisi neden constructor üzerinden verilmektedir?
**Dependency Injection (Bağımlılık Enjeksiyonu)** uygulamak için bildirim servisi `CihazYoneticisi` içinde `new` ile oluşturulmayıp dışarıdan constructor aracılığıyla parametre olarak alınır. Bu yaklaşım sınıflar arasındaki bağımlılığı azaltır (gevşek bağlılık / loose coupling), kodun test edilebilirliğini artırır ve farklı bildirim servislerinin kolayca değiştirilip kullanılabilmesini sağlar.

### 4. Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları:
* **Single Responsibility Principle (Tek Sorumluluk Prensibi):** Her sınıfın yalnızca tek bir görevi olması amaçlanmıştır. `Program` sınıfı sadece menüyü, `Cihaz` alt sınıfları sadece kendi durumlarını, `KonsolBildirimServisi` sadece bildirim göndermeyi, `CihazYoneticisi` ise yalnızca cihaz yönetimini üstlenir.
* **Open/Closed Principle (Açık/Kapalı Prensip):** Sistemin gelişime açık, değişime kapalı olması hedeflenmiştir. Yeni bir cihaz türü (`IAyarlanabilir` veya `Cihaz` türevi) ya da yeni bir bildirim servisi (`IBildirimServisi` türevi) eklendiğinde mevcut yönetici kodları değiştirilmeden sisteme entegre edilebilir.
* **Liskov Substitution Principle (Liskov Yerine Geçme Prensibi):** `Lamba`, `Klima` ve `GuvenlikSistemi` sınıfları temel sınıf olan `Cihaz` yerine sorunsuzca kullanılabilir ve `CihazYoneticisi` içindeki tek bir `List<Cihaz>` listesinde birlikte yönetilebilir.
* **Interface Segregation Principle (Arayüz Ayrımı Prensibi):** Tüm cihazlara tek bir geniş arayüz dayatmak yerine, yalnızca ayarlanabilir cihazlar (`Lamba` ve `Klima`) için `IAyarlanabilir` arayüzü oluşturulmuş; `GuvenlikSistemi` kullanmadığı bir metodu uygulamaya zorlanmamıştır.
* **Dependency Inversion Principle (Bağımlılığın Tersine Çevrilmesi Prensibi):** Üst seviye modül olan `CihazYoneticisi`, alt seviye somut sınıf olan `KonsolBildirimServisi`'ne değil, soyutlama olan `IBildirimServisi` arayüzüne bağımlı kılınmıştır.
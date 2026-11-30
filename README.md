🚗 Araç Servis ve Bakım Otomasyonu
Akın Önal
C# Windows Forms ve MySQL kullanılarak geliştirilmiş; Çok Katmanlı Mimari (N-Tier / N-Layer) standartlarına, sorumlulukların ayrılması (Separation of Concerns) prensibine ve güvenli veritabanı yönetim ilkelerine tam uyumlu masaüstü araç servis otomasyonudur.

-------------------------------------

📌 İçindekiler
Proje Hakkında
Kullanılan Teknolojiler
Yazılım Mimarisi (Katmanlar)
Veritabanı Tasarımı ve İlişkiler
Uygulama Özellikleri (CRUD)
Kurulum ve Çalıştırma
Güvenlik ve Kod Standartları

--------------------------------------
📖 Proje Hakkında

Bu proje, bir teknik araç servisinin günlük operasyonel süreçlerini (müşteri kaydı, müşteriye ait araçların tanımlanması, servis kabulü, onarım ve bakım işlemlerinin takibi, işçilik/malzeme ücret hesaplamaları ve gelir istatistikleri) merkezi ve hatasız bir şekilde yönetmek için geliştirilmiştir.

Uygulamada Spagetti Kod yaklaşımı tamamen engellenmiş; formların doğrudan SQL çalıştırmadığı, tüm işlemlerin UI ➔ Validator ➔ Service ➔ Repository ➔ Model akışıyla denetlendiği endüstri standardı bir mimari uygulanmıştır.

--------------------------------------
🛠 Kullanılan Teknolojiler
Programlama Dili: C# (.NET Framework 4.7.2 / Windows Forms)
Veritabanı: MySQL (MariaDB / XAMPP)
Veri Erişim Kütüphanesi: ADO.NET (MySql.Data)
Geliştirme Ortamı: Visual Studio 2022
Mimari: N-Layer Mimari

---------------------------------------------------------------------------------------------
🏛 Yazılım Mimarisi (Katmanlar)

Proje, birbirine gevşek bağlı (loosely coupled) ve tek bir sorumluluğa odaklanmış 5 ana katmandan oluşur:
┌─────────────────────────────────────────────────────────────┐
│ 1. Presentation Layer (Formlar / UI)                        │
│    - Kullanıcıdan veri toplar, servis sonucunu gösterir.    │
└──────────────────────────────┬──────────────────────────────┘
                               │ (Model iletir)
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 2. Validation Layer (Doğrulama Katmanı)                     │
│    - Boş alan, format, minimum uzunluk, negatif değer vb.   │
└──────────────────────────────┬──────────────────────────────┘
                               │ (Geçerliyse devam eder)
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 3. Business Logic Layer (Servis Katmanı)                    │
│    - Mükerrer kayıt, tutar hesabı, iş kuralları denetimi.   │
└──────────────────────────────┬──────────────────────────────┘
                               │ (İşlemi onaylar)
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 4. Data Access Layer (Repository Katmanı)                   │
│    - Parametreli ADO.NET SQL (INSERT/UPDATE/DELETE/SELECT). │
└──────────────────────────────┬──────────────────────────────┘
                               │ (Sorguyu yürütür)
                               ▼
┌─────────────────────────────────────────────────────────────┐
│ 5. Database (MySQL - arac_servis_db)                        │
└─────────────────────────────────────────────────────────────┘
  ★ Ortak Katman: Model (Varlık Sınıfları & Sonuç Nesneleri)

  ----------------------------------------------------------------------------------
🗄 Veritabanı Tasarımı ve İlişkiler

Veritabanı adı: arac_servis_db (Karakter Seti: utf8mb4_unicode_ci)

Sistemde birbiriyle yabancı anahtar (Foreign Key - ON DELETE CASCADE) ile bağlı 3 temel tablo bulunmaktadır:

1. musteriler Tablosu

Müşteri kimlik ve irtibat bilgilerini saklar:

Id (INT, PK, AI)
Ad (VARCHAR(50))
Soyad (VARCHAR(50))
Telefon (VARCHAR(20))
Email (VARCHAR(100))
Adres (TEXT)
KayitTarihi (DATETIME)
2. araclar Tablosu

Müşterilere zimmetli araçları saklar:

Id (INT, PK, AI)
MusteriId (INT, FK ➔ musteriler.Id)
Plaka (VARCHAR(20), UNIQUE)
Marka (VARCHAR(50))
Model (VARCHAR(50))
Yil (INT)
YakitTuru (VARCHAR(30))
Kilometre (INT)
SasiNo (VARCHAR(50))
KayitTarihi (DATETIME)
3. servis_kayitlari Tablosu

Araçların servis, bakım ve onarım iş emirlerini saklar:

Id (INT, PK, AI)
AracId (INT, FK ➔ araclar.Id)
GirisTarihi (DATETIME)
CikisTarihi (DATETIME, Nullable)
Durum (VARCHAR(30) - Kabul Edildi, İşlemde, Parça Bekleniyor, Tamamlandı, Teslim Edildi)
Sikayet (TEXT)
YapilanIslemler (TEXT)
IscilikUcreti (DECIMAL(10,2))
MalzemeUcreti (DECIMAL(10,2))
ToplamTutar (DECIMAL(10,2))
-------------------------------------------------------------------------------------------
✨ Uygulama Özellikleri (CRUD)
----------------------------------------------------------------------------
👤 Müşteri Yönetimi:
Yeni müşteri kaydı ekleme (Create).
Kayıtlı müşteriyi ve iletişim bilgilerini güncelleme (Update).
Müşteriyi ve müşteriye bağlı tüm araç/servis geçmişini güvenle silme (Delete).
İsim, soyisim, telefon veya e-posta bazında anlık canlı arama (Read).
-----------------------------------------------------------------------------
🚘 Araç Yönetimi:
Müşteriye ait yeni araç tanımlama (Create).
Plaka teklik kontrolü (mükerrer plaka engelleme).
Marka, model, yıl, yakıt tipi, kilometre ve şasi no güncelleme (Update).
Aracı ve servis geçmişini sistemden silme (Delete).
Plaka ve araç modeline göre anlık filtreleme (Read).
-----------------------------------------------------------------------------
🔧 Servis & Bakım Kayıtları:
Servise gelen araca iş emri açma ve şikayet kaydı (Create).
İşçilik ve malzeme ücretlerinden otomatik toplam tutar hesaplama.
Servis durumunu güncelleme (Kabul Edildi, İşlemde, Parça Bekleniyor, Tamamlandı, Teslim Edildi) (Update).
Çıkış tarihi otomatik atama veya manuel çıkış kaydı.
Servis kaydı silme (Delete).
Servis durumu veya plakaya göre filtreleme ve arama (Read).
----------------------------------------------------------------------------
📊 Gösterge Paneli (Dashboard):
Üst başlıkta anlık sayaçlar: Toplam Müşteri, Kayıtlı Araç Sayısı, Aktif Servisteki Araçlar ve Toplam Ciro (₺).
Canlı MySQL sunucu bağlantı testi butonu ve durum göstergesi.
Son yapılan servis işlemlerinin tek tabloda özet listesi.
----------------------------------------------------------------------------
🛡 Güvenlik ve Kod Standartları
SQL Injection Koruması: Sorguların hiçbiri string birleştirme (+) ile yazılmamıştır. Tüm sorgular cmd.Parameters.AddWithValue() ile parametreli hazırlanmıştır.
Kaynak Yönetimi (Connection Leak Önleme): Tüm veritabanı bağlantıları (MySqlConnection), komutlar (MySqlCommand) ve okuyucular (MySqlDataReader), using blokları içerisine alınarak işi biter bitmez havuza iade edilir.
Doğrulama ve Hata Yönetimi: Hatalı veri girişleri veritabanına ulaşmadan önce Validator katmanında engellenir; veritabanı istisnaları ise kullanıcı dostu bildirim pencereleriyle karşılanır.
----------------------------------------------------------------------------
🚀 Kurulum ve Çalıştırma
1. Gereksinimler:
Windows İşletim Sistemi
Visual Studio 2022 (.NET Masaüstü Geliştirme iş yükü yüklü)
XAMPP / WampServer veya bağımsız MySQL Sunucusu (Port: 3306)
2. Veritabanının Kurulması:
XAMPP Control Panel üzerinden MySQL servisini başlatın (Start).
phpMyAdmin'e gidin veya MySQL konsolunu açın.
Proje klasöründeki veritabani_kurulum.sql dosyasının içeriğini SQL sekmesinde çalıştırın. (Veritabanı, 3 tablo ve örnek kayıtlar otomatik oluşturulur).
3. Projenin Çalıştırılması:
AracServisOtomasyonu.slnx veya AracServisOtomasyonu.csproj dosyasını Visual Studio ile açın.
DbBaglanti.cs dosyasındaki bağlantı cümlesinin XAMPP varsayılan ayarlarına (localhost, root, şifresiz) ayarlandığından emin olun:
"Server=localhost;Database=arac_servis_db;Uid=root;Pwd=;Charset=utf8mb4;"
Visual Studio üst menüsünden Derle ➔ Çözümü Yeniden Derle yapın.
F5 tuşuna basarak otomasyonu başlatın.
🛡 Güvenlik ve Kod Standartları
SQL Injection Koruması: Sorguların hiçbiri string birleştirme (+) ile yazılmamıştır. Tüm sorgular cmd.Parameters.AddWithValue() ile parametreli hazırlanmıştır.
Kaynak Yönetimi (Connection Leak Önleme): Tüm veritabanı bağlantıları (MySqlConnection), komutlar (MySqlCommand) ve okuyucular (MySqlDataReader), using blokları içerisine alınarak işi biter bitmez havuza iade edilir.
Doğrulama ve Hata Yönetimi: Hatalı veri girişleri veritabanına ulaşmadan önce Validator katmanında engellenir; veritabanı istisnaları ise kullanıcı dostu bildirim pencereleriyle karşılanır.
------------------------------------------------------------------------------

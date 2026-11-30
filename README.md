# YMH219 - Key Event Logger (Eğitsel Keylogger)

## Proje Açıklaması
Bu proje,  eğitsel amaçlı bir klavye olay izleyicisi masaüstü uygulamasıdır. Uygulama, **yalnızca kendi penceresi aktif (odakta) iken** gerçekleştirilen klavye girişlerini yakalayıp; basılan tuşun adını, sanal tuş kodunu, modifikatör tuş durumunu (`Ctrl`, `Alt`, `Shift`) ve zaman damgasını arayüzde listeler. Kullanıcı isterse bu kayıtları yerel bir `.txt` dosyasına aktarır.

> **Güvenlik ve Kapsam Notu:** Bu uygulama tamamen eğitsel amaçlarla geliştirilmiştir. Global keyboard hook, arka planda gizli çalışma, sistem başlangıcında otomatik çalışma, başka uygulamalardan veri toplama veya ağ üzerinden veri gönderme gibi zararlı işlevler **içermemektedir**.

## Kullanılan Teknolojiler ve Mimari
* **Dil:** C#
* **Platform / Framework:** .NET 10.0 — Windows Forms (WinForms)
* **Geliştirme Ortamı:** Visual Studio 2026
* **Mimari Yaklaşım:** Nesne Tabanlı Programlama (OOP) ilkelerine uygun olarak veri modeli (`KeyLogEntry`), iş mantığı/dosya yönetimi (`KeyLoggerManager`) ve kullanıcı arayüzü (`Form1`) birbirinden ayrılmıştır.
* **Kullanılan Temel Sınıflar ve Kütüphaneler:** `System.Windows.Forms` (`KeyEventArgs`, `SaveFileDialog`), `System.IO` (`StreamWriter`), `System.Linq`

## Kurulum ve Çalıştırma Adımları
1. Bu depoyu bilgisayarınıza klonlayın veya ZIP olarak indirin:
   ```bash
   git clone [https://github.com/YusufHexx/YMH219-KeyEventLogger.git](https://github.com/YusufHexx/YMH219-KeyEventLogger.git)
   ```
2. Proje klasörü içerisindeki `.sln` (Solution) dosyasını **Visual Studio 2026** (veya .NET 10 SDK yüklü uyumlu bir Visual Studio sürümü) ile açın.
3. Üst menüden **Build > Build Solution** (`Ctrl + Shift + B`) seçeneği ile projeyi derleyin.
4. **Start** (`F5`) butonuna basarak uygulamayı çalıştırın.

## Uygulamanın Temel Özellikleri
* **Odak Tabanlı Olay Yakalama (`KeyPreview` & `KeyDown`):** Sadece uygulama penceresi aktifken klavye tuşlarını yakalar.
* **Kayıt Kontrolü:** **Başlat** ve **Durdur** butonları ile kayıt süreci anlık olarak yönetilir ve üst paneldeki durum rozeti renk/metin olarak güncellenir.
* **Detaylı Log Formatı:** Her tuş basımı `[Tarih Saat.Milisaniye] Tuş Adı (Kod) [Modifikatör]` formatında kaydedilir.
* **Canlı İstatistikler:** Alt bilgi çubuğunda toplam basılan tuş sayısı ve en sık kullanılan tuş gerçek zamanlı hesaplanır.
* **Liste Temizleme:** **Temizle** butonu ile kullanıcı onayı alınarak mevcut kayıt listesi ve istatistikler sıfırlanır.
* **Dosyaya Aktarma (`.txt`):** **Dosyaya Kaydet** butonu ile `SaveFileDialog` üzerinden seçilen konuma UTF-8 formatında rapor dosyası oluşturulur.

## Ekran Görüntüleri

### 1. Kayıt Aktif Durumu ve Canlı İstatistikler
![Kayıt Aktif Ekranı](screenshots/01_kayit_aktif.png)

### 2. Kayıt Durdurulmuş Hali ve Dosyaya Kaydetme İşlemi
![Dosyaya Kaydetme Ekranı](screenshots/02_dosyaya_kaydetme.png)

### 3. Oluşturulan `.txt` Çıktı Dosyası Görünümü
![TXT Çıktı Görünümü](screenshots/03_txt_cikti.png)

## Bilinen Sınırlamalar ve Geliştirme Notları
* Uygulama güvenlik ve ders kapsamı kuralları gereği yalnızca kendi penceresi odaklandığında tuş olaylarını algılar; pencere simge durumuna küçültüldüğünde veya başka bir pencereye geçildiğinde kayıt almaz.
* İlerleyen sürümlerde kayıtları tarih/saat aralığına göre filtreleme ve CSV/JSON formatında dışa aktarma özellikleri eklenebilir.

## Öğrenci Bilgileri
* **Adı Soyadı:** Yusuf Tilli
* **Öğrenci Numarası:** 260541301
* **Ders:** YMH 219 - Nesne Tabanlı Programlama
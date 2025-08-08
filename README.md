## Sinema Otomasyonu (WinForms, .NET Framework 4.6.1)

Windows Forms tabanlı bilet satış ve seans yönetimi uygulaması. Çift rol (Yönetici/Personel) desteği, koltuk planı üzerinden bilet satışı/iptali, film-salon-seans yönetimi, satış listeleri ve günlük/aylık raporlar içerir. Veritabanı olarak Microsoft Access (`.mdb`) kullanır.

### İçindekiler
- Özellikler
- Ekranlar
- Mimarî ve Teknik Detaylar
- Proje Yapısı
- Gereksinimler
- Kurulum ve Çalıştırma
- Veritabanı Şeması
- Konfigürasyon Notları (Önemli)
- Bilinen Sorunlar ve İyileştirme Önerileri
 - Ekran Görüntüleri

---

### Özellikler
- Yönetici ve Personel girişleri (rol bazlı buton görünürlüğü)
- Film ekleme (afiş/resim dahil), salon ekleme, seans ekleme
- Seans listeleme (tarih ile filtre veya tüm seanslar)
- Koltuk planı üzerinden bilet satışı ve iptali
- Satışlar ekranı (listeleme ve toplam satış tutarı)
- Raporlar: Günlük ve Aylık kazanç
- Kullanıcı işlemleri (yönetici/personel kullanıcı ekleme/silme)

### Ekranlar
- `Form1` (Giriş): Yönetici/Personel login
- `anaekran`: Ana panel; film/salon/seans seçimi, koltuk planı, bilet sat/iptal, menü
- `filmekle`: Film bilgisi ve afiş ekleme
- `salonekle`: Salon ekleme
- `seansekle`: Film-salon için seans ekleme (radyo butonlarıyla saat seçimi)
- `seanslistele`: Tarihe göre seans listeleme veya tüm seanslar
- `satislar`: Satış kayıtlarını listeleme ve toplam tutar
- `rapor`: Günlük ve aylık kazanç
- `kullaniciislemleri`: Yönetici/personel kullanıcı yönetimi

### Mimarî ve Teknik Detaylar
- Platform: .NET Framework 4.6.1, Windows Forms
- Dil: C#
- Veritabanı: Microsoft Access (`snmvt.mdb`), OLE DB sağlayıcı: `Microsoft.Jet.OLEDB.4.0`
- Veri erişimi: `System.Data.OleDb`, parametreli sorgular (bazı yerlerde string birleştirme var; bkz. İyileştirme)
- Tipli DataSet: `sinema.xsd` (özellikle `Satis_Bilgileri` için TableAdapter)
- 3. parti paketler (NuGet):
  - `CircularProgressBar` (2.8.0.16)
  - `WinFormAnimation` (1.6.0.4)

### Proje Yapısı
```
Sinema Otomasyonu/
  ├─ sinemaotomasyon/              # Çalışan proje (önerilen)
  │  ├─ sinemaotomasyon/
  │  │  ├─ App.config
  │  │  ├─ Program.cs
  │  │  ├─ Form1.*                 # Giriş
  │  │  ├─ anaekran.*              # Ana panel, koltuk planı ve satış
  │  │  ├─ filmekle.*
  │  │  ├─ salonekle.*
  │  │  ├─ seansekle.*
  │  │  ├─ seanslistele.*
  │  │  ├─ satislar.*
  │  │  ├─ rapor.*
  │  │  ├─ kullaniciislemleri.*
  │  │  ├─ sinema.xsd / *.xsc / *.xss / sinema.Designer.cs
  │  │  ├─ Resources/              # Görseller
  │  │  ├─ snmvt.mdb               # Access veritabanı (çıktıya kopyalanır)
  │  │  └─ packages.config         # NuGet bağımlılıkları
  │  └─ sinemaotomasyon.sln
  └─ Dogan production/             # Aynı projenin ikinci bir kopyası
```

### Gereksinimler
- Windows 10/11
- Visual Studio 2017 veya üzeri (Öneri: 2022)
- .NET Framework 4.6.1 Developer Pack
- OLE DB Jet sağlayıcısı 32-bit gereksinimi nedeniyle proje hedef mimarisi `x86` olmalıdır

### Kurulum ve Çalıştırma
1) Visual Studio ile açın: `sinemaotomasyon/sinemaotomasyon.sln`
2) NuGet paketlerini geri yükleyin (Visual Studio otomatik yapar)
3) Proje Özellikleri > Build: Platform target olarak `x86` seçin
4) `snmvt.mdb` dosyasının çıktı klasörüne kopyalandığından emin olun (projede `Always` olarak ayarlı)
5) Başlat projesi `sinemaotomasyon` olsun ve Debug/Release derleyip çalıştırın

MSBuild ile derleme (opsiyonel):
- Geliştirici Komut İstemi (VS) ile çözümü derleyebilirsiniz: `msbuild sinemaotomasyon.sln /p:Platform=x86 /p:Configuration=Release`

### Veritabanı Şeması (alanlar koddan derlenmiştir)
- `Film_Bilgileri(FilmId, FilmAdi, Yonetmen, FilmTuru, FilmSuresi, Tarih, Yapimyili, Resim)`
- `salonekle(SalonId, SalonAdi)`
- `Seans_Bilgileri(SeansId, FilmAdi, SalonAdi, Tarih, Seans)`
- `Satis_Bilgileri(SatisId, KoltukNo, SalonAdi, FilmAdi, Tarih, Tarih2, Saat, Ad, Soyad, Ucret)`
- `yoneticigiris(ID, kad, sifre)`
- `personelgiris(Kimlik, kad, sifre)`

Notlar:
- `Tarih` metin olarak günün tarihi (örn. "dd MMMM yyyy dddd"), `Tarih2` seans tarihi olarak kullanılıyor.
- Para alanı `Ucret` metin tutuluyor; sayı/para tipine çevrilmesi önerilir (bkz. İyileştirme).

### Konfigürasyon Notları (Önemli)
- `App.config` içinde iki bağlantı dizesi tanımlı:
  - `|DataDirectory|\snmvt.mdb` (önerilen, uygulama çıktısına göre)
  - Mutlak yol: `C:\Users\dogan\OneDrive\Masaüstü\snmvt.mdb`
- Kod içerisinde pek çok yerde mutlak yol kullanımı mevcut. Taşınabilirlik için tüm bağlantıların `ConfigurationManager.ConnectionStrings` üzerinden `|DataDirectory|` kullanan tek bir bağlantıya toplanması önerilir.
- `x86` hedefi şarttır. Jet 4.0 sağlayıcısı 64-bit süreçte çalışmaz.

### Bilinen Sorunlar ve İyileştirme Önerileri
- Bağlantı dizesi tekrarı ve sabit yol kullanımı:
  - Tek bir yardımcı sınıf ile merkezi bağlantı yönetimi yapılmalı.
- Bazı sorgularda string birleştirme var (SQL enjeksiyon riski ve hata):
  - Tüm sorgular parametreli hale getirilmeli (`OleDbCommand.Parameters`).
- Tarih karşılaştırmaları metin biçiminde yapılıyor:
  - `Tarih`/`Tarih2` alanları tarih tipine dönüştürülmeli; karşılaştırmalar tarih tipi ile yapılmalı.
- `Ucret` metin tutuluyor:
  - Sayısal/para tipine (Currency/Decimal) çevrilmeli, toplamlarda parse hataları önlenmeli.
- Koltuk planı:
  - Anlık doluluk renklendirmesi zaten var; performans ve UI/UX için koltuk bileşenleri tek sefer oluşturulup durum güncellenebilir.
- Rol bazlı yetki:
  - Yönetici ekranları (Raporlar/Kullanıcı işlemleri) kod tarafında daha merkezi bir yetki kontrolüyle açılmalı.

### Hızlı Kullanım Senaryosu
1) Yönetici/Personel girişi yapın (`Form1`).
2) Film ekleyin (`filmekle`).
3) Salon ekleyin (`salonekle`).
4) Film için seans ekleyin (`seansekle`).
5) Ana ekranda film/salon/tarih/seans seçip koltuk üzerinden bilet satın (`anaekran`).
6) Gerekirse bilet iptal edin; koltuk rengi beyaza döner.
7) Satışları ve toplamları görün (`satislar`), raporlara bakın (`rapor`).

### Ekran Görüntüleri

Ekran görüntülerini `docs/screenshots/` klasörüne kaydedin; README bu dosyaları doğrudan görsel olarak gösterir.

<table>
  <tr>
    <td>
      <img src="docs/screenshots/form1-giris.png" alt="Giriş (Form1)" width="420"/>
      <div align="center"><sub>Giriş (Form1)</sub></div>
    </td>
    <td>
      <img src="docs/screenshots/seansekle.png" alt="Seans Ekle" width="420"/>
      <div align="center"><sub>Seans Ekle</sub></div>
    </td>
  </tr>
  <tr>
    <td>
      <img src="docs/screenshots/anaekran-koltuk-plani.png" alt="Ana Ekran - Koltuk Planı ve Bilet Satış" width="420"/>
      <div align="center"><sub>Ana Ekran - Koltuk Planı ve Bilet Satış</sub></div>
    </td>
    <td>
      <img src="docs/screenshots/satislar.png" alt="Satışlar" width="420"/>
      <div align="center"><sub>Satışlar</sub></div>
    </td>
  </tr>
  
</table>



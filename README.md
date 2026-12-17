# 💜 Birlikte Varız

**Güçlü kadınlar, güçlü yarınlar.**

Birlikte Varız, kadın hakları, toplumsal farkındalık ve dayanışmayı desteklemek amacıyla geliştirilmiş bir masaüstü otomasyon uygulamasıdır.

Yönetim Bilişim Sistemleri bölümü Veri Tabanı Yönetim Sistemleri dersi final projesi kapsamında geliştirilmiştir.

![Hoş Geldiniz](Screenshots/HosgeldinizEkrani.png)

## 🎯 Projenin Amacı

Kadın hakları hakkında bilgiye erişimi kolaylaştırmak, toplumsal olayları kayıt altına almak, destek kuruluşlarını ve dayanışma etkinliklerini tek bir uygulamada toplamak amaçlanmıştır.

## 💻 Kullanılan Teknolojiler

- C# Windows Forms
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio
- .NET Framework 4.7.2
- ADO.NET
- GitHub

## 🗄️ Veritabanı Tasarımı

Veritabanı, 3NF normalizasyon ilkeleri gözetilerek tasarlanan 5 ilişkili tablodan oluşmaktadır.

| Tablo | Görevi |
|---|---|
| Kategoriler | Kategori yönetimi |
| Olaylar | Toplumsal olay kayıtları |
| KadinHaklari | Haklar ve yasal dayanaklar |
| DestekKuruluslari | Destek ve iletişim bilgileri |
| Etkinlikler | Dayanışma etkinlikleri |

Tüm tablolar Kategoriler tablosu üzerinden Primary Key ve Foreign Key ilişkileriyle birbirine bağlanmıştır.

### Veritabanı Diyagramı

![Veritabanı Diyagramı](DatabaseDiagram.png)

## ⚙️ Teknik Özellikler

| SQL Yapısı | Sayı | Kullanım Amacı |
|---|---:|---|
| Stored Procedure | 27 | CRUD işlemleri ve istatistikler |
| Trigger | 5 | Veri bütünlüğü ve hatalı işlem kontrolü |
| Index | 4 | Sorgu performansını destekleme |
| View | 6 | Analiz sonuçlarının görüntülenmesi |
| Özel Sorgu | 6 | İstatistiksel analiz |

Beş tablonun tamamında ekleme, listeleme, güncelleme ve silme işlemleri Stored Procedure kullanılarak gerçekleştirilmiştir.

Trigger yapılarıyla hatalı veri girişleri, gelecek tarihli olay kayıtları, toplu silme işlemleri ve ilişkili kategorilerin silinmesi kontrol edilmektedir.

## 📊 İstatistiksel Analizler

- En fazla olay kaydı bulunan şehir
- Şehirlere göre destek kuruluşları
- Yaklaşan etkinlikler
- Kategorilere göre olay dağılımı
- En fazla etkinlik düzenleyen
- Aylara göre olay sayıları

İstatistikler yalnızca uygulamadaki kayıtları kapsamaktadır.

## 🌸 Uygulama Ekranları

### Ana Sayfa
![Ana Sayfa](Screenshots/AnaSayfa.png)

### Kategori Yönetimi
![Kategoriler](Screenshots/Kategoriler.png)

### Olay Yönetimi
![Olaylar](Screenshots/Olaylar.png)

### Kadın Hakları
![Kadın Hakları](Screenshots/KadinHaklari.png)

### Destek Kuruluşları
![Destek Kuruluşları](Screenshots/DestekKuruluslari.png)

### Dayanışma Etkinlikleri
![Etkinlikler](Screenshots/Etkinlikler.png)

### İstatistikler
![İstatistikler](Screenshots/Istatistikler.png)

## 📁 Proje Klasörleri

- **BirlikteVariz:** C# uygulama dosyaları
- **SQL:** Tablo, Stored Procedure, Trigger, Index, View ve özel sorgu dosyaları
- **Screenshots:** Uygulama ekran görüntüleri
- **DatabaseDiagram.png:** Veritabanı ilişki diyagramı

## 🚀 Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden indirin.
2. SSMS üzerinden SQL/TamKurulum.sql dosyasını çalıştırın.
3. Birlikte Varız veritabanının oluştuğunu kontrol edin.
4. Gerekirse SqlBaglanti.cs dosyasındaki sunucu adını düzenleyin.
5. BirlikteVariz.slnx dosyasını Visual Studio ile açın.
6. F5 tuşuna basarak uygulamayı çalıştırın.

**Not:** TamKurulum.sql, aynı isimde veritabanının bulunmadığı ortamda bir kez çalıştırılmalıdır. Diğer SQL dosyalarının ayrıca çalıştırılması gerekmez.

## ✅ Proje Geliştirme Planı

- [x] Proje konusunun belirlenmesi
- [x] Veritabanı tasarımı ve tablo ilişkileri
- [x] Veritabanı diyagramının oluşturulması
- [x] CRUD Stored Procedure işlemleri
- [x] Trigger ve Index yapıları
- [x] Özel sorgular ve View yapıları
- [x] C# arayüz tasarımı
- [x] Veritabanı bağlantısı
- [x] İstatistik ekranının oluşturulması
- [x] Veri girişleri ve uygulama testleri
- [x] Tam kurulum dosyasının hazırlanması
- [x] GitHub yüklemeleri ve dokümantasyon

---

💜 *Bilgiyle güçlen, dayanışmayla değiştir.*

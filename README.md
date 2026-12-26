# Zorbalığa Dur De! – İyilik Macerası

## Projenin Amacı

Bu proje, Görsel Programlama dersi kapsamında geliştirilen eğitici ve etkileşimli bir masaüstü oyunudur.

Oyunun amacı, çocuklara akran zorbalığı konusunda farkındalık kazandırmak, empati duygusunu geliştirmek ve günlük hayatta karşılaşabilecekleri durumlarda doğru davranışları öğretmektir.

## Kullanılan Teknolojiler

- C#
- Windows Forms
- .NET Framework 4.8
- SQLite
- System.Windows.Forms.DataVisualization (Chart)
- CSV dosyalama işlemleri
- Visual Studio
- Git ve GitHub

## Oyunun Özellikleri

- Kullanıcı kayıt ve giriş sistemi
- Kullanıcıya özel oyun geçmişi
- İki farklı oyun seviyesi
- Puan hesaplama sistemi
- Doğru ve yanlış cevap kontrolü
- Oyun süresinin kaydedilmesi
- Etkileşimli karakter tepkileri
- Başarı ve rozet sistemi
- Grafiklerle performans analizi
- Oyun sonuçlarının CSV dosyasına aktarılması
- Formlar arasında veri aktarımı

## Oyun Seviyeleri

### Seviye 1 – Okulda İyilik

- 5 farklı görev bulunmaktadır.
- Her doğru cevap 10 puan kazandırır.
- Maksimum puan: 50

### Seviye 2 – Zorbalığa Karşı Birlik

- 5 farklı görev bulunmaktadır.
- Her doğru cevap 20 puan kazandırır.
- Maksimum puan: 100

Oyunun toplam maksimum puanı 150'dir.

## Kullanılan Formlar

1. LoginForm – Kullanıcı giriş ekranı
2. RegisterForm – Kullanıcı kayıt ekranı
3. MainMenuForm – Ana menü
4. GameForm – Oyun ekranı
5. AchievementsForm – Başarılar ve rozetler
6. StatisticsForm – İstatistik ve grafik ekranı

## Veritabanı

Projede SQLite veritabanı kullanılmaktadır. Kullanıcı bilgileri ve oyun sonuçları veritabanında saklanmaktadır.

Her kullanıcı kendi puanlarını, başarılarını ve oyun geçmişini görüntüleyebilmektedir.

## Grafik ve Dosyalama İşlemleri

İstatistik ekranında Chart bileşeni kullanılarak:

- Seviyelere göre en yüksek puanlar
- Doğru ve yanlış cevap oranları

grafiksel olarak gösterilmektedir.

Oyun geçmişi CSV dosyası olarak dışa aktarılabilmektedir.

## Karakter Tasarımı

Oyunun ana karakteri Elin'dir. Karakter, oyuncunun cevaplarına ve oyun sonucuna göre farklı görsel tepkiler vermektedir.

## Kurulum ve Çalıştırma

1. Projeyi GitHub üzerinden ZIP olarak indirin.
2. ZIP dosyasını çıkartın.
3. ZorbaligaDurDe.sln dosyasını Visual Studio ile açın.
4. .NET Framework 4.8'in kurulu olduğundan emin olun.
5. NuGet paketlerini geri yükleyin.
6. Projeyi F5 tuşuyla çalıştırın.

### SQLite Bağlantı Sorunu ve Çözümü

SQLite.Interop.dll hatası alınması durumunda,
Visual Studio üzerinden Araçlar > NuGet Paket Yöneticisi >
Paket Yöneticisi Konsolu açılmalıdır.

Aşağıdaki komut çalıştırılmalıdır:

```powershell
Update-Package System.Data.SQLite.Core -Reinstall
```

Ardından proje Ctrl + Shift + B ile derlenmeli
ve F5 ile yeniden çalıştırılmalıdır.

SQLite veritabanı uygulama tarafından otomatik olarak oluşturulur.
Ayrıca bir veritabanı sunucusu kurulması gerekmez.

## Geliştirici

Tasnim Almouhabani

Karabük Üniversitesi

Yazılım Mühendisliği

Görsel Programlama Dersi – 2026

---

Küçük bir iyilik, büyük bir değişim!

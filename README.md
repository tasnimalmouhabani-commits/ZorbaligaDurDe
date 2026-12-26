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

## Projenin Çalıştırılması

1. GitHub üzerinden proje indirilir.
2. ZorbaligaDurDe.sln dosyası Visual Studio ile açılır.
3. Gerekli NuGet paketleri geri yüklenir.
4. Proje derlenir.
5. Başlat (F5) seçeneği ile oyun çalıştırılır.
6. Yeni kullanıcı kaydı oluşturularak oyuna giriş yapılır.

## Geliştirici

Tasnim Almouhabani

Karabük Üniversitesi

Yazılım Mühendisliği

Görsel Programlama Dersi – 2026

---

Küçük bir iyilik, büyük bir değişim!

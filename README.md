# Gelişmiş Nesne Algılama Programı (ObjectDetection)

OpenCV tabanlı C# Windows Forms uygulaması ile geliştirilmiş gelişmiş nesne algılama ve takip programı.

## 🚀 Özellikler

### Algılama Yöntemleri
- **Cascade Classifier**: Yüz algılama
- **HOG Descriptor**: İnsan algılama
- **Template Matching**: Şablon eşleştirme
- **Contour Detection**: Kontur algılama
- **Color Detection**: Renk tabanlı algılama
- **Edge Detection**: Kenar algılama

### Kullanıcı Arayüzü
- Modern ve kullanıcı dostu Windows Forms arayüzü
- Gerçek zamanlı video görüntüleme
- Algılanan nesnelerin listesi
- Ayarlanabilir algılama parametreleri
- Gelişmiş ayarlar paneli

### Görüntüleme Seçenekleri
- Konturları göster/gizle
- Sınır kutularını göster/gizle
- Etiketleri göster/gizle
- Güven değerlerini göster/gizle
- Ayarlanabilir eşik değerleri

## 📋 Gereksinimler

- Windows 10/11
- .NET 6.0 veya üzeri
- Visual Studio 2022 (önerilen)
- Webcam veya USB kamera

## 🛠️ Kurulum

1. Projeyi klonlayın veya indirin
2. Visual Studio 2022'de `ObjScanner2.sln` dosyasını açın
3. NuGet paketlerinin otomatik olarak yüklendiğinden emin olun
4. Projeyi derleyin ve çalıştırın

### Gerekli NuGet Paketleri
- OpenCvSharp4 (4.8.0.20230708)
- OpenCvSharp4.runtime.win (4.8.0.20230708)
- OpenCvSharp4.Extensions (4.8.0.20230708)
- System.Drawing.Common (7.0.0)

## 🎯 Kullanım

1. **Programı Başlatın**: Uygulamayı çalıştırın
2. **Kamerayı Başlatın**: "Başlat" butonuna tıklayın
3. **Algılama Yöntemini Seçin**: Dropdown menüden istediğiniz yöntemi seçin
4. **Ayarları Yapılandırın**: "Ayarlar" butonuna tıklayarak parametreleri ayarlayın
5. **Sonuçları İzleyin**: Algılanan nesneler sağ panelde listelenir

## ⚙️ Ayarlar

### Genel Ayarlar
- **Eşik Değeri**: Algılama hassasiyeti (0-255)
- **Minimum Nesne Boyutu**: En küçük algılanacak nesne boyutu
- **Maksimum Nesne Boyutu**: En büyük algılanacak nesne boyutu
- **Minimum Güven**: Algılama için minimum güven değeri

### Görüntüleme Ayarları
- **Konturları Göster**: Algılanan konturları görüntüle
- **Sınır Kutularını Göster**: Algılanan nesnelerin etrafına kutu çiz
- **Etiketleri Göster**: Nesne türlerini göster
- **Güven Değerlerini Göster**: Algılama güven değerlerini göster

### Gelişmiş Ayarlar
- **Nesne Takibi**: Algılanan nesneleri takip et
- **Takip Geçmişi**: Takip edilecek frame sayısı
- **Algılamaları Kaydet**: Sonuçları dosyaya kaydet
- **Kayıt Yolu**: Kayıt klasörü

## 🏗️ Proje Yapısı

```
ObjScanner2/
├── Core/
│   ├── ObjectDetector.cs      # Ana algılama sınıfı
│   └── CameraManager.cs        # Kamera yönetimi
├── Models/
│   └── DetectedObject.cs       # Veri modelleri
├── UI/
│   └── SettingsForm.cs         # Ayarlar formu
├── MainForm.cs                 # Ana form
├── Program.cs                  # Uygulama giriş noktası
└── ObjScanner.csproj          # Proje dosyası
```

## 🔧 Geliştirme

### Yeni Algılama Yöntemi Ekleme
1. `ObjectDetector.cs` dosyasında yeni method ekleyin
2. `Initialize()` metoduna yeni case ekleyin
3. `ProcessFrame()` metoduna yeni case ekleyin
4. UI'da yeni seçenek ekleyin

### Performans Optimizasyonu
- Frame boyutunu küçültün
- Gereksiz görüntü işleme adımlarını kaldırın
- Multi-threading kullanın
- GPU desteği ekleyin

## 🐛 Bilinen Sorunlar

- Haar cascade dosyaları manuel olarak eklenmelidir
- Yüksek çözünürlükte performans düşüşü olabilir
- Bazı kameralarda uyumluluk sorunları olabilir

## 📝 Lisans

Bu proje MIT lisansı altında lisanslanmıştır.

## 🤝 Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Değişikliklerinizi commit edin (`git commit -m 'Add some AmazingFeature'`)
4. Branch'inizi push edin (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun








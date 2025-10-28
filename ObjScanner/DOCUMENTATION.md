# ObjScanner2 - Gelişmiş Nesne Algılama Programı

## Proje Hakkında
Bu proje, OpenCV kütüphanesi kullanılarak C# Windows Forms ile geliştirilmiş gelişmiş bir nesne algılama uygulamasıdır. Gerçek zamanlı kamera akışından çeşitli nesneleri algılayabilir ve kullanıcıya görsel geri bildirim sağlar.

## Teknik Özellikler

### Kullanılan Teknolojiler
- **.NET 6.0**: Modern C# framework
- **Windows Forms**: Kullanıcı arayüzü
- **OpenCvSharp4**: OpenCV'nin C# wrapper'ı
- **System.Drawing**: Görüntü işleme

### Algılama Algoritmaları
1. **Haar Cascade Classifier**: Yüz algılama için
2. **HOG Descriptor**: İnsan algılama için
3. **Template Matching**: Şablon eşleştirme
4. **Contour Detection**: Kontur tabanlı algılama
5. **Color Detection**: Renk tabanlı algılama
6. **Edge Detection**: Kenar algılama

## Mimari Yapı

### Core Katmanı
- `ObjectDetector`: Ana algılama sınıfı, tüm algılama algoritmalarını yönetir
- `CameraManager`: Kamera bağlantısı ve frame yakalama işlemlerini yönetir

### Models Katmanı
- `DetectedObject`: Algılanan nesne bilgilerini tutar
- `DetectionSettings`: Algılama parametrelerini tutar
- `DetectionStatistics`: İstatistiksel verileri tutar

### UI Katmanı
- `MainForm`: Ana uygulama formu
- `SettingsForm`: Ayarlar formu

## Performans Optimizasyonları

### Görüntü İşleme
- Frame boyutu optimizasyonu (640x480)
- Gereksiz işlemlerin minimize edilmesi
- Memory management (Mat nesnelerinin düzgün dispose edilmesi)

### UI Responsiveness
- Timer tabanlı güncelleme (30 FPS)
- Asenkron işlemler
- Progress feedback

## Güvenlik ve Hata Yönetimi

### Exception Handling
- Try-catch blokları ile hata yakalama
- Kullanıcı dostu hata mesajları
- Graceful degradation

### Resource Management
- IDisposable pattern kullanımı
- Memory leak önleme
- Kamera kaynaklarının düzgün serbest bırakılması

## Gelecek Geliştirmeler

### Planlanan Özellikler
- [ ] Deep Learning tabanlı algılama (YOLO, SSD)
- [ ] Multi-threading desteği
- [ ] GPU acceleration
- [ ] Video dosyası işleme
- [ ] Algılama sonuçlarını kaydetme
- [ ] Plugin sistemi
- [ ] Web API desteği

### Performans İyileştirmeleri
- [ ] SIMD optimizasyonları
- [ ] Memory pooling
- [ ] Async/await pattern
- [ ] Background processing

## Test Stratejisi

### Unit Tests
- Core algoritmaların test edilmesi
- Model sınıflarının test edilmesi
- Edge case'lerin test edilmesi

### Integration Tests
- Kamera entegrasyonu testleri
- UI bileşenleri testleri
- End-to-end senaryolar

### Performance Tests
- Memory usage monitoring
- CPU usage profiling
- Frame rate analysis

## Deployment

### Build Configuration
- Debug: Geliştirme için
- Release: Production için
- NuGet paket bağımlılıkları

### System Requirements
- Windows 10/11
- .NET 6.0 Runtime
- Webcam veya USB kamera
- Minimum 4GB RAM
- DirectX 11 desteği

## Troubleshooting

### Yaygın Sorunlar
1. **Kamera açılmıyor**: Kamera sürücülerini kontrol edin
2. **Düşük performans**: Frame boyutunu küçültün
3. **Memory leak**: Uygulamayı yeniden başlatın
4. **Algılama çalışmıyor**: Ayarları kontrol edin

### Debug Modu
- Console output aktifleştirin
- Exception details'i gösterin
- Performance counters'ı izleyin

## Kod Standartları

### Naming Conventions
- PascalCase: Sınıf ve method isimleri
- camelCase: Local değişkenler
- UPPER_CASE: Constants

### Code Organization
- Single Responsibility Principle
- Dependency Injection
- Interface segregation
- Clean code practices

## Dokümantasyon

### API Documentation
- XML comments kullanımı
- IntelliSense desteği
- Code examples

### User Manual
- Step-by-step kullanım kılavuzu
- Screenshot'lar
- Video tutorials

---

Bu dokümantasyon projenin teknik detaylarını ve geliştirme sürecini açıklamaktadır. Güncellemeler için README.md dosyasını takip edin.






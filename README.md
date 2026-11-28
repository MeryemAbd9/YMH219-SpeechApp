# Ses Asistanım (Speech-to-Text ve Text-to-Speech)

**Ders:** Nesne Tabanlı Programlama (YMH 219)
**Öğrenci:** Meryem Abdurrahman
**Numara:** 250541605

## Proje Hakkında
Ses ve metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulamasıdır. Kullanıcı yazdığı metni sesli okutabilir ve mikrofondan söylediklerini metne dönüştürebilir.

## Özellikler
### Yazıdan sese (Text-to-Speech)
- Metni sesli okuma
- Oku, Duraklat / Devam et, Durdur ve Temizle işlevleri
- Yüklü sesler arasından ses seçimi
- Okuma hızını ayarlama
- Metni .txt dosyasına kaydetme

### Sesten yazıya (Speech-to-Text)
- Mikrofondan gelen konuşmayı metne dönüştürme
- Tanınan cümleleri saat bilgisiyle listeleme
- Tanınan konuşmayı okuma alanına aktarma ve sesli okutma
- Sonuçları .txt dosyasına kaydetme

### Genel
- Hangi işlemin aktif olduğunu gösteren durum göstergesi (Hazır, Okunuyor, Duraklatıldı, Dinleniyor)
- Mikrofon veya konuşma tanıma dili bulunamadığında anlaşılır hata mesajı
- Pencere kapanırken ses motorlarının kapatılması (IDisposable)

## Sınıflar
- **SesOkuyucu:** Metni sesli okur (SpeechSynthesizer); okuma bitince olay (event) ile haber verir
- **SesDinleyici:** Mikrofondan konuşmayı tanır (SpeechRecognitionEngine); tanınan metni olay ile bildirir
- **YuvarlakButon:** Button sınıfından miras alan, kenarları yumuşak çizilen özel buton
- **Form1:** Kullanıcı arayüzü ve olaylar

## Kullanılan Teknolojiler
- C# / .NET 10
- Windows Forms
- NuGet: **System.Speech** (Microsoft)

## Çalıştırma
1. Projeyi Visual Studio ile açın (System.Speech paketi otomatik geri yüklenir).
2. F5 tuşuna basarak çalıştırın.
3. Konuşma tanıma için bilgisayarda bir mikrofon ve Windows konuşma dili (ör. İngilizce) yüklü olmalıdır.

## Ekran Görüntüleri
![Sesli okuma](screenshots/ekran1.png)
![Konuşma tanıma](screenshots/ekran2.png)

## Bilinen Sınırlamalar
- Konuşma tanıma, Windows'ta yüklü dile bağlıdır; Türkçe çoğu sistemde desteklenmez, bu yüzden genellikle İngilizce kullanılır.
- Türkçe sesli okuma için bilgisayarda Türkçe bir ses (ör. Microsoft Tolga) yüklü olmalıdır.
- Uygulama yalnızca Windows'ta çalışır.
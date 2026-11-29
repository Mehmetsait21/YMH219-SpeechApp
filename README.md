# Speech-to-Text ve Text-to-Speech Uygulaması (YMH219-SpeechApp)

Ses ve metin arasında çift yönlü dönüşüm yapan bir Windows Forms uygulaması.
Kullanıcı yazdığı metni sesli okutabilir; mikrofondan alınan konuşmayı metne
dönüştürebilir.

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi olarak geliştirilmiştir.

## Kullanılan Teknolojiler
- C# / .NET 9 (`net9.0-windows10.0.19041.0`)
- Windows Forms
- **Windows.Media.SpeechSynthesis** + **Windows.Media.Playback (MediaPlayer)** — metinden sese
- **Windows.Media.SpeechRecognition** — sesten metne (sürekli dikte)
- Ek NuGet paketi kullanılmamıştır (Windows API'leri hedef çerçeve üzerinden kullanılır)

> **Geliştirme notu:** Başlangıçta `System.Speech` NuGet paketi kullanıldı; ancak bu paket
> Windows ARM64 üzerinde "Speech is not supported on this platform" hatası verdiği için
> Windows.Media API'lerine geçildi.

## Kurulum ve Çalıştırma
1. Visual Studio 2022 veya üzerini ".NET masaüstü geliştirme" iş yüküyle kurun.
2. Depoyu klonlayın:
   `git clone https://github.com/Mehmetsait21/YMH219-SpeechApp.git`
3. `SpeechApp` klasöründeki çözümü açın ve F5 ile çalıştırın.

Speech-to-Text için Windows ayarları:
- **Ayarlar → Saat ve dil → Dil ve bölge:** konuşma tanıma destekli bir dil (ör. English (United States)) yüklü olmalı
- **Ayarlar → Gizlilik ve güvenlik → Konuşma:** "Çevrimiçi konuşma tanıma" açık olmalı
- **Ayarlar → Gizlilik ve güvenlik → Mikrofon:** masaüstü uygulamalarının erişimine izin verilmeli

## Özellikler
**Metinden Sese (TTS)**
- RichTextBox'taki metni sesli okuma
- Oku / Duraklat–Devam Et / Durdur / Temizle
- Okunan kelimenin sarı renkle vurgulanması
- Yüklü sesler arasından seçim (Türkçe ses varsa otomatik seçilir)
- Okuma hızı ayarı (−10 … +10)
- Metni .txt dosyasına kaydetme

**Sesten Metne (STT)**
- Mikrofondan sürekli dikte, tanınan cümlelerin zaman damgasıyla listelenmesi
- Dil seçimi (bilgisayarda yüklü dikte dilleri)
- Dinlemeyi Başlat / Durdur / Temizle
- Tanınan metni .txt dosyasına kaydetme

**Genel**
- Üstte hangi işlemin aktif olduğunu gösteren renkli gösterge
- Mikrofon bulunamadığında, izin verilmediğinde, dil yüklü olmadığında veya
  konuşma servisine erişilemediğinde anlaşılır hata mesajları

## Ekran Görüntüleri

### Metin Okunurken
![Okuma](screenshots/1.png)

### Okuma Duraklatıldığında
![Duraklatma](screenshots/2.png)

### Sesten Metne
![Sesten metne](screenshots/3.png)

## Proje Yapısı
- `MetinOkuyucu.cs` — Metinden sese: sentezleme, oynatma, duraklatma, ses/hız seçimi, kelime vurgulama olayları
- `SesTanima.cs` — Sesten metne: dil listesi, sürekli tanıma oturumu, hata mesajlarının açıklanması
- `Form1.cs` — Arayüz olayları ve durum göstergesi

## Bilinen Sınırlamalar / Geliştirme Notları
- Konuşma tanıma çevrimiçi servis kullanır; internet bağlantısı gerekir.
- Türkçe dikte desteği Windows sürümüne ve yüklü dil paketlerine bağlıdır.
- Proje sanal makinede (UTM, Windows ARM) geliştirildiği için mikrofon erişimi
  sanal makine ayarlarına bağlıdır.

## Geliştiren
- Ad Soyad: Mehmet Sait TAYŞİ
- Öğrenci No: 250541074

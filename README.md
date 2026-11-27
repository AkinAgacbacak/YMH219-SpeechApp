# 🎙️ YMH219 - Speech-to-Text / Text-to-Speech

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![System.Speech](https://img.shields.io/badge/NuGet-System.Speech-004880?style=for-the-badge&logo=nuget&logoColor=white)

Ses ve metin arasında çift yönlü dönüşüm yapan Windows Forms uygulaması.
Sol tarafta yazılan metin **sesli okunur (TTS)**, sağ tarafta mikrofondan (veya bir `.wav` dosyasından)
gelen konuşma **metne dönüştürülür (STT)**. Windows'un yerleşik konuşma motoru `System.Speech` ile çalışır, internet gerekmez.

<p align="center">
  <img src="screenshots/02_sesten_metne.png" width="700" alt="Sesten metne">
</p>

## 📸 Ekran Görüntüleri

| Metin okunuyor (okunan kelime seçili) | Sesten metne (zaman damgalı sonuçlar) |
|:---:|:---:|
| ![TTS](screenshots/01_metin_okunuyor.png) | ![STT](screenshots/02_sesten_metne.png) |

## ✨ Özellikler

**Text-to-Speech**
- `RichTextBox`'taki metni okuma, okunan kelimeyi seçili gösterme
- **Oku / Duraklat-Devam Et / Durdur / Temizle**
- Yüklü **ses (voice) seçimi**, **hız** (-10..10) ve **ses seviyesi** (0..100) ayarı
- Metni **.wav dosyası** olarak kaydetme

**Speech-to-Text**
- **Mikrofonu Dinle / Durdur** ile sürekli dikte (`DictationGrammar`)
- Mikrofon yerine **.wav dosyasından** tanıma
- Konuşurken anlık tahmin ("Duyulan: ...")
- Sonuçları **zaman damgası ve güven yüzdesiyle** listeleme
- Tanınan metni **.txt** olarak kaydetme

**Ortak**
- Üstte **"Aktif işlem"** göstergesi (Boşta / Metin okunuyor / Duraklatıldı / Dinleniyor) ve renk değişimi
- Mikrofon yoksa, tanıyıcı yüklü değilse veya dosya okunamazsa anlaşılır **hata mesajı**

## 🧱 Sınıf Tasarımı

| Sınıf | Görevi |
|---|---|
| `TextToSpeechService` | `SpeechSynthesizer`'ı sarar: ses listesi, hız, seviye, `Speak/Pause/Resume/Stop`, wav'a kaydetme; `StateChanged`, `WordReached`, `Completed` olayları |
| `SpeechToTextService` | `SpeechRecognitionEngine`'i sarar: yüklü diller, mikrofon/wav girişi, `Recognized`, `Hypothesis`, `Stopped` olayları |
| `RecognitionResult` | Tanınan cümle: zaman, metin, güven (record) |
| `MainForm` | Arayüz, butonlar, aktif işlem göstergesi, hata mesajları |

Servis olayları farklı thread'den gelebileceği için form, arayüzü `BeginInvoke` ile günceller.
Form kapanırken servisler `Dispose` edilir (kaynak yönetimi).

## 🛠️ Kullanılan Teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- NuGet: **`System.Speech`** (Windows konuşma API'si)

## ▶️ Kurulum ve Çalıştırma

1. `git clone https://github.com/AkinAgacbacak/YMH219-SpeechApp.git`
2. `SpeechApp.slnx`'i Visual Studio ile açın (NuGet paketi otomatik yüklenir) ve `F5`'e basın.

veya:
```bash
dotnet run --project SpeechApp
```

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- `System.Speech` sadece **Windows'ta** çalışır.
- Konuşma tanıma, Windows'ta **yüklü olan dillerle** çalışır. Çoğu sistemde sadece **en-US** tanıyıcı bulunur;
  Türkçe dikte için Windows'a Türkçe konuşma paketi gerekir (Ayarlar → Zaman ve dil → Konuşma).
- Türkçe metin, Türkçe ses yüklü değilse İngilizce sesle (David/Zira) okunur ve telaffuz bozuk olabilir.
- Ekran görüntüsündeki STT sonucu, uygulamanın TTS ile ürettiği bir `.wav` dosyasından tanınmıştır.

## 👤 Öğrenci

- **Ad Soyad:** Akın Ağaçbacak
- **Öğrenci No:** 250542018
- **Ders:** YMH 219 - Nesne Tabanlı Programlama

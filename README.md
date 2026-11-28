# YMH219 - Flappy Bird Masaüstü Oyunu

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, Windows Forms ve C# tabanlı bir Flappy Bird klonudur. Projede nesne tabanlı programlama (OOP) prensipleri, olay yönetimi (Event Handling), zamanlayıcı döngüsü (Game Loop) ve GDI+ ile çift arabelleğe alma (Double Buffering) teknikleri kullanılmıştır.

---

## 👤 Öğrenci Bilgileri

* **Adı Soyadı:** Mustafa Murat Hilaloğlu
* **Öğrenci Numarası:** 240541025
* **Ders:** Nesne Tabanlı Programlama (YMH 219)

---

## 🛠️ Kullanılan Teknolojiler ve Kütüphaneler

* **Programlama Dili:** C# 12 / .NET 10.0 (Windows Forms)
* **Grafik Motoru:** GDI+ (System.Drawing) ile vektörel ve çift arabellekli (Double Buffered) çizim
* **Olay Yönetimi:** Form `KeyDown`, `Paint` ve `System.Windows.Forms.Timer` döngüsü (~60 FPS)

---

## 🌟 Uygulamanın Temel Özellikleri

1. **Gelişmiş Nesne Tabanlı Mimari (OOP):**
   * `Bird` Sınıfı: Kuşun konumu, dikey ivmesi, yerçekimi, zıplama kuvveti, açı dönüşü ve çiziminden sorumludur.
   * `PipePair` Sınıfı: Üst ve alt boruların koordinatları, dinamik açıklık (gap), hareket hızı ve dikdörtgensel sınır çarpışma kontrolünü (`IntersectsWith`) yönetir.
   * `GameEngine` Sınıfı: Oyun durumlarını (`Ready`, `Running`, `GameOver`, `Paused`), ekran kaydırmayı, nesne listesini ve ana oyun döngüsünü koordine eder.
   * `ScoreManager` Sınıfı: Mevcut skoru ve en yüksek skoru yönetir; skorları yerel `highscore.txt` dosyasına kalıcı olarak kaydeder.

2. **Fizik ve Çarpışma Mekaniği:**
   * Kuş klavye ile yukarı doğru zıplar ve yerçekimi etkisiyle doğal bir ivmeyle aşağı düşer.
   * Borular veya zemine temas anında oyun durur ve Game Over durumu tetiklenir.

3. **Dinamik Zorluk ve Seviye:**
   * Skor arttıkça seviye yükselir, boruların geçiş hızı artar ve aralık dengelenir.

4. **Kullanıcı Kontrolleri:**
   * **[BOŞLUK] (Space)** veya **[YUKARI OK]:** Zıpla / Oyuna Başla
   * **[R]:** Yeniden Başlat (Restart)
   * **[P]:** Duraklat / Devam Et (Pause/Resume)

---

## 📸 Ekran Görüntüleri

### 1. Oyun İçi Oynanış (Gameplay)
![Oynanış Ekranı](screenshots/screenshot1_gameplay.png)

### 2. Oyun Sonu (Game Over & Skor Kartı)
![Oyun Sonu Ekranı](screenshots/screenshot2_gameover.png)

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
* Windows 10/11
* .NET SDK (8.0, 9.0 veya 10.0) ya da Visual Studio 2022+

### Terminal Üzerinden Çalıştırma:
```bash
# Proje dizinine gidin
cd YMH219-FlappyBird

# Projeyi derleyin ve çalıştırın
dotnet run
```

### Visual Studio ile Çalıştırma:
1. `YMH219-FlappyBird.csproj` dosyasını Visual Studio ile açın.
2. `F5` tuşuna basarak projeyi derleyip başlatın.

---

## 📝 Bilinen Sınırlamalar ve Geliştirme Notları

* Oyun pencereli modda sabit boyutlu (FixedSingle) olarak tasarlanmıştır, ekran boyutu 464x601 pikseldir.
* Yüksek skor bilgisi uygulamanın çalıştığı dizindeki `highscore.txt` dosyasında saklanmaktadır; dosya silinse bile uygulama çökmez, sıfırdan oluşturur.

# 🚀 NoCode Platform - Diagram Tabanlı Geliştirme Sistemi

## 📋 Proje Açıklaması

Bu proje, kullanıcıların **kod yazmadan** aşağıdaki işlemleri diagram ve görsel arayüzlerle yapabilmesini sağlayan profesyonel bir No Code Platform'dur.

### 🎯 Ana Özellikler

1. **🗄️ Database Designer** - Diagram ile veritabanı ve tablo oluşturma
2. **🔌 API Endpoint Builder** - Görsel olarak REST API endpoint'leri tasarlama
3. **✅ Validation Rule Builder** - Ekrandan validasyon kuralları oluşturma
4. **🔄 Business Logic Designer** - Diagram ile iş mantığı ve workflow tasarlama
5. **🎭 View Designer** - Drag & Drop ile Bootstrap 5 tabanlı sayfalar oluşturma

## 🏗️ Teknoloji Stack

- **Backend:** ASP.NET Core 8 MVC
- **Frontend:** Bootstrap 5, HTML5, CSS3, JavaScript
- **Font:** Inter (Google Fonts)
- **Tema:** Koyu tema (#121A21 arka plan)

## 📁 Proje Yapısı

```
NoCodePlatform.Web/
├── Controllers/
│   ├── HomeController.cs (Dashboard)
│   ├── DatabaseController.cs (Veritabanı Tasarımı)
│   ├── EndpointController.cs (API Endpoint Builder)
│   ├── ValidationController.cs (Validasyon Kuralları)
│   ├── BusinessLogicController.cs (İş Mantığı Tasarımı)
│   ├── UIDesignerController.cs (UI Tasarımcı)
│   ├── SettingsController.cs (Ayarlar)
│   └── ProjectController.cs (Projeler)
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _Sidebar.cshtml
│   ├── Home/Index.cshtml (Dashboard)
│   ├── Database/Index.cshtml
│   ├── Endpoint/Index.cshtml
│   ├── Validation/Index.cshtml
│   ├── BusinessLogic/Index.cshtml
│   ├── UIDesigner/Index.cshtml
│   ├── Settings/Index.cshtml
│   └── Project/Index.cshtml
└── wwwroot/
    └── css/
        └── custom.css (Koyu tema ve özel stiller)
```

## 🎨 Tamamlanan Ekranlar

### ✅ 1. Dashboard (Ana Sayfa)
- Proje istatistikleri (Devam eden, Tamamlanan, Görevler)
- Yaklaşan görevler listesi
- Bildirimler listesi
- Üst navbar ile arama ve kullanıcı profili

**Erişim:** `http://localhost:5000/`

### ✅ 2. Veritabanı / Tablo Oluşturma
- Tablolar ve SQL Editor sekmeli yapı
- Boş durum mesajları
- Tablo oluşturma butonu
- Diyagram arayüzü yer tutucusu

**Erişim:** `http://localhost:5000/Database`

### ✅ 3. Endpoint Oluşturma
- Endpoint adı, yönlendirme, metot seçimi
- Parametreler tablosu
- Kimlik doğrulama ayarları
- Sürüm kontrolü
- Geri al, karşılaştır ve kaydet butonları

**Erişim:** `http://localhost:5000/Endpoint`

### ✅ 4. Validasyon Kuralları
- Ön tanımlı kurallar (pill badges)
- Yeni kural ekleme formu
- Mevcut kurallar tablosu
- Veri tipi, uzunluk ve zorunlu alan ayarları

**Erişim:** `http://localhost:5000/Validation`

### ✅ 5. İş Mantığı Tasarımı
- Sol panel: Form alanları (Endpoint, Parametreler, Yanıtlar)
- Sağ panel: Canvas/Diyagram önizleme alanı
- Kaydet ve Test Et butonları

**Erişim:** `http://localhost:5000/BusinessLogic`

### ✅ 6. UI Tasarımcı (Kullanıcı Arayüz Tasarımı)
- Üst navbar (Ana Sayfa, Projeler, Şablonlar, vb.)
- Sol panel: Proje bilgileri, şablonlar, bileşen paleti
- Orta panel: Canlı önizleme canvas alanı
- Görsel/Kod sekmeli yapı
- Bileşen arama
- Drag & Drop bileşenler (Düğme, Metin, Tablo, Giriş, Resim, Video)

**Erişim:** `http://localhost:5000/UIDesigner`

### ✅ 7. Ayarlar
- Ön tanımlı kurallar
- Yeni kural ekleme formu
- Mevcut kurallar tablosu (Validasyon ile benzer)

**Erişim:** `http://localhost:5000/Settings`

### ✅ 8. Projeler
- Proje kartları (Durum, son güncelleme)
- Yeni proje oluştur butonu

**Erişim:** `http://localhost:5000/Project`

## 🎨 Tasarım Özellikleri

### Renk Paleti
- **Arka Plan:** #121A21 (Koyu gri)
- **İkincil Arka Plan:** #1A2633
- **Sidebar:** #243647
- **Beyaz Metin:** #FFFFFF
- **İkincil Metin:** #91ADC9
- **Kenarlık:** #334D66
- **Mavi Vurgu:** #1273D4

### Bileşenler
- ✅ Sidebar menü (sabit, sol taraf)
- ✅ Üst navbar (bazı sayfalarda)
- ✅ Form alanları (koyu tema)
- ✅ Butonlar (Primary, Secondary)
- ✅ Tablolar (başlık, satırlar)
- ✅ Sekmeler (Tabs)
- ✅ Boş durum mesajları
- ✅ İstatistik kartları
- ✅ Görev/Bildirim listeleri
- ✅ Bileşen paleti
- ✅ Canvas/Önizleme alanı

## 🚀 Projeyi Çalıştırma

### 1. Gereksinimleri Kontrol Edin
```bash
dotnet --version  # .NET 8.0 veya üzeri olmalı
```

### 2. Projeyi Çalıştırın
```bash
cd NoCodePlatform.Web
dotnet run
```

### 3. Tarayıcıda Açın
```
http://localhost:5000
```

veya

```
https://localhost:5001
```

## 📝 Sayfa Navigasyonu

Tüm sayfalar sol sidebar menüsünden erişilebilir:

1. **Panom** → Dashboard (Ana Sayfa)
2. **Projeler** → Proje Listesi
3. **Veritabanı** → Tablo Tasarımı
4. **API Endpoint'leri** → Endpoint Builder
5. **Validasyon Kuralları** → Kural Yönetimi
6. **İş Mantığı** → İş Akışı Tasarımı
7. **UI Tasarımcı** → Arayüz Oluşturucu
8. **Ayarlar** → Sistem Ayarları

## 🎯 Önemli Notlar

### Tamamlanan Özellikler
✅ Tüm sayfa tasarımları Bootstrap 5 ile oluşturuldu
✅ Koyu tema uygulandı
✅ Responsive tasarım (mobil uyumlu)
✅ Sidebar navigasyon
✅ Form elemanları
✅ Tablolar ve listeler
✅ Boş durum mesajları
✅ Canvas/Önizleme alanları

### Gelecek Adımlar (Backend Entegrasyonu)
⏳ Controller'larda iş mantığı implementasyonu
⏳ Veritabanı entegrasyonu (Entity Framework Core)
⏳ API endpoint'leri
⏳ Validasyon kuralları implementasyonu
⏳ Diagram canvas JavaScript entegrasyonu
⏳ Drag & Drop fonksiyonelliği

## 🔧 Özelleştirme

### Renkleri Değiştirmek
`wwwroot/css/custom.css` dosyasındaki `:root` değişkenlerini düzenleyin:

```css
:root {
    --bg-dark: #121A21;
    --accent-blue: #1273D4;
    /* ... diğer renkler */
}
```

### Sidebar Menüsünü Güncellemek
`Views/Shared/_Sidebar.cshtml` dosyasını düzenleyin.

### Yeni Sayfa Eklemek
1. Controller oluşturun: `Controllers/YeniSayfaController.cs`
2. View oluşturun: `Views/YeniSayfa/Index.cshtml`
3. Sidebar'a link ekleyin: `_Sidebar.cshtml`

## 📞 Destek

- **Proje Sahibi:** Mehmet
- **Platform:** ASP.NET Core 8 + Bootstrap 5
- **Dil:** Türkçe (Tüm arayüz)

---

**Tüm tasarımlar Figma'dan referans alınarak Bootstrap 5 ile kodlanmıştır. ✨**


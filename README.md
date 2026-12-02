# 🐾 Veteriner Kliniği Randevu ve Hasta Takip Sistemi

---

## 📋 Öğrenci Bilgileri

| | |
|---|---|
| **Proje Başlığı** | Veteriner Kliniği Randevu ve Hasta Takip Sistemi |
| **Öğrenci Numarası** | G201210562 |
| **Adı Soyadı** | Fuad Aishan |
| **Ders Grubu** | G |
| **GitHub** | [https://github.com/fuadaishan30-glitch/VeterinerKlinigi](https://github.com/fuadaishan30-glitch/VeterinerKlinigi) |

---

## 1. Proje Tanıtımı

Bu proje, **ASP.NET Core MVC (.NET 8)** kullanılarak geliştirilmiş kapsamlı bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**'dir.

Sistem, veteriner kliniklerinin sunduğu hizmetleri, veteriner hekimlerin uzmanlık alanlarını, evcil hayvanların muayene ve aşı geçmişini ve hayvan sahiplerinin randevularını yönetebilecek şekilde tasarlanmıştır.

Ayrıca sistem, **MCP (Model Context Protocol)** sunucusu aracılığıyla yapay zekâ asistanlarının (Claude Desktop, VS Code vb.) doğrudan uygulamaya erişebilmesini sağlar. Böylece bir kullanıcı yapay zekâ asistanına *"Pamuk'un bir sonraki aşısı ne zaman?"* diye sorduğunda asistan cevabı doğrudan bu uygulamadan alabilir.

### 🎯 Sistem Rolleri

| Rol | Yetkiler |
|-----|----------|
| **Admin** | Tüm sistemi yönetir (klinik, hizmet, veteriner, kullanıcılar, randevular) |
| **Veteriner** | Kendi randevularını onaylar/reddeder, muayene notu girer |
| **Üye (Hayvan Sahibi)** | Evcil hayvanlarını kaydeder, aşı takibi yapar, randevu alır |

### ✨ Temel Özellikler

- 🏥 Çoklu klinik ve hizmet yönetimi
- 👨‍⚕️ Veteriner hekim yönetimi (uzmanlık alanları ve çalışma saatleri)
- 🐾 Evcil hayvan kaydı (tür, ırk, kilo, doğum tarihi)
- 💉 Aşı kayıtları ve yaklaşan doz takibi
- 📅 Online randevu alma (çakışma kontrolü ile)
- ✅ Randevu onay/red mekanizması
- 📝 Muayene notları
- 🔌 REST API (DTO + LINQ)
- 🤖 MCP Server (3 araç)

---

## 2. Kullanılan Teknolojiler

- **ASP.NET Core MVC** (.NET 8 LTS)
- **C#**
- **SQLite** + **Entity Framework Core** (Code First, Migration)
- **ASP.NET Core Identity** (Rol bazlı yetkilendirme)
- **LINQ**
- **Bootstrap 5**
- **HTML5, CSS3, JavaScript, jQuery**
- **ModelContextProtocol.AspNetCore** (MCP C# SDK)

---

## 3. Veritabanı Modeli (ER Diyagramı)

![ER Diyagramı](screenshots/er-diagram.png)

### 📊 Tablolar ve İlişkiler

| Tablo | Açıklama | İlişkiler |
|-------|----------|-----------|
| `Klinikler` | Veteriner klinikleri | 1-N Hizmetler, 1-N Veterinerler |
| `Hizmetler` | Sunulan hizmetler (muayene, aşı, kısırlaştırma, vb.) | N-1 Klinik, 1-N Randevular |
| `Veterinerler` | Veteriner hekimler | N-1 Klinik, 1-N Uygunluklar, 1-N Randevular |
| `VeterinerUygunluklari` | Hekimlerin haftalık çalışma saatleri | N-1 Veteriner |
| `HayvanSahipleri` | Hayvan sahipleri (Identity ile bağlantılı) | 1-N Hayvanlar |
| `Hayvanlar` | Evcil hayvanlar | N-1 HayvanSahibi, 1-N AsiKayitlari, 1-N Randevular |
| `AsiKayitlari` | Aşı geçmişi ve sonraki doz tarihleri | N-1 Hayvan |
| `Randevular` | Randevular (hayvan + veteriner + hizmet) | N-1 Hayvan, N-1 Veteriner, N-1 Hizmet |

### 🔑 İlişki Diyagramı (Özet)

```
Klinik (1) ────< (N) Hizmet
Klinik (1) ────< (N) Veteriner
Veteriner (1) ──< (N) VeterinerUygunluk
Veteriner (1) ──< (N) Randevu
HayvanSahibi (1) ──< (N) Hayvan
Hayvan (1) ────< (N) AsiKaydi
Hayvan (1) ────< (N) Randevu
Hizmet (1) ────< (N) Randevu
```

---

## 4. Ekran Görüntüleri

### 4.1 Ana Sayfa

![Ana Sayfa](screenshots/home.png)

### 4.2 Giriş Yap

![Giriş Yap](screenshots/login.png)

### 4.3 Kayıt Ol

![Kayıt Ol](screenshots/register.png)

### 4.4 Hizmetler Listesi

![Hizmetler](screenshots/hizmetler.png)

### 4.5 Veterinerler Listesi

![Veterinerler](screenshots/veterinerler.png)

### 4.6 Hayvanlarım

![Hayvanlarım](screenshots/hayvanlar.png)

### 4.7 Randevu Alma

![Randevu Al](screenshots/randevu-olustur.png)

### 4.8 Randevular Listesi

![Randevular](screenshots/randevular.png)

### 4.9 Aşı Kayıtları

![Aşılar](screenshots/asilar.png)

### 4.10 Admin Paneli

![Admin Paneli](screenshots/admin.png)

---

## 5. REST API Uçları

Projede **3 farklı API controller** bulunmaktadır. Tümü **DTO** döndürür ve doğru HTTP durum kodlarını kullanır.

### 5.1 Tüm Veterinerleri Listeleme

**İstek:**

```http
GET /api/veteriner
Authorization: Bearer <token> (veya cookie)
```

**Cevap (200 OK):**

```json
[
  {
    "id": 1,
    "adSoyad": "Ahmet Yılmaz",
    "uzmanlik": "Küçük Hayvan",
    "klinikAdi": "Merkez Veteriner Kliniği"
  },
  {
    "id": 2,
    "adSoyad": "Ayşe Kaya",
    "uzmanlik": "Cerrahi",
    "klinikAdi": "Merkez Veteriner Kliniği"
  }
]
```

### 5.2 Belirli Bir Hizmet İçin Uygun Veterinerler

**İstek:**

```http
GET /api/veteriner/hizmet/1
```

**Cevap (200 OK):**

```json
[
  {
    "id": 1,
    "adSoyad": "Ahmet Yılmaz",
    "uzmanlik": "Küçük Hayvan",
    "klinikAdi": "Merkez Veteriner Kliniği"
  }
]
```

### 5.3 Hayvanın Aşı Kayıtları

**İstek:**

```http
GET /api/asi/1
```

**Cevap (200 OK):**

```json
[
  {
    "id": 1,
    "asiAdi": "Kuduz Aşısı",
    "yapilmaTarihi": "2025-11-15T00:00:00",
    "sonrakiDozTarihi": "2026-11-15T00:00:00",
    "yaklasan": true
  },
  {
    "id": 2,
    "asiAdi": "Karma Aşı",
    "yapilmaTarihi": "2025-06-10T00:00:00",
    "sonrakiDozTarihi": "2026-06-10T00:00:00",
    "yaklasan": false
  }
]
```

**Cevap (404 Not Found) — Hayvan yoksa:**

```json
{
  "mesaj": "Hayvan bulunamadı."
}
```

### 5.4 Hizmet Bazında Ciro Raporu (LINQ)

**İstek:**

```http
GET /api/rapor/hizmet
Authorization: Bearer <token> (sadece Admin)
```

**Cevap (200 OK):**

```json
[
  {
    "hizmetAdi": "Genel Muayene",
    "randevuSayisi": 15,
    "toplamCiro": 3750.00
  },
  {
    "hizmetAdi": "Aşı Uygulama",
    "randevuSayisi": 22,
    "toplamCiro": 3300.00
  },
  {
    "hizmetAdi": "Kısırlaştırma",
    "randevuSayisi": 3,
    "toplamCiro": 4500.00
  }
]
```

> **Not**: Bu rapor **LINQ GroupBy** kullanılarak hazırlanmıştır ve sadece onaylanmış/tamamlanmış randevuları içerir.

### 📋 HTTP Durum Kodları

| Kod | Anlam | Kullanım |
|-----|-------|----------|
| `200` | OK | Başarılı GET istekleri |
| `201` | Created | Yeni kayıt oluşturma (genişletilebilir) |
| `400` | Bad Request | Geçersiz veri |
| `401` | Unauthorized | Kimlik doğrulanmamış |
| `403` | Forbidden | Yetki yok |
| `404` | Not Found | Kayıt bulunamadı |

---

## 6. MCP (Model Context Protocol) Araçları

Projede **3 MCP aracı** bulunmaktadır. Bunlardan **en az biri veri yazan** araçtır (`RandevuOlustur`).

### 6.1 Kullanılabilir Araçlar

| Araç | Açıklama | Parametreler | Tür |
|------|----------|--------------|-----|
| `UygunSaatler` | Belirli bir günde uygun saatleri listeler | hizmetId, veterinerId, tarih | Okuma |
| `AsiTakvimi` | Hayvanın geçmiş ve yaklaşan aşılarını döner | hayvanAdi | Okuma |
| `RandevuOlustur` | Yeni randevu oluşturur (Bekliyor durumunda) | hayvanAdi, hizmetId, veterinerId, tarihSaat | **Yazma** |

### 6.2 MCP Sunucu Yapılandırması

MCP sunucusu, **MVC ve REST API ile aynı servis katmanını** (`IRandevuService`, `IHayvanService`) kullanır. Bu sayede iş kuralları tek bir yerde yazılmıştır.

```csharp
// Program.cs içinde
builder.Services.AddMcpServer()
    .WithTools<UygunSaatlerTool>()
    .WithTools<AsiTakvimiTool>()
    .WithTools<RandevuOlusturTool>();

// ...

app.MapMcp("/mcp");
```

### 6.3 MCP Inspector ile Test

MCP araçları, **MCP Inspector** kullanılarak test edilebilir:

```bash
npx @modelcontextprotocol/inspector
```

Ardından Inspector'da MCP sunucu URL'si olarak şunu girin:

```
http://localhost:5000/mcp
```

### 6.4 MCP Çağrı Örnekleri

#### Örnek 1: `AsiTakvimi`

**İstek:**

```json
{
  "method": "tools/call",
  "params": {
    "name": "AsiTakvimi",
    "arguments": {
      "hayvanAdi": "Pamuk"
    }
  }
}
```

**Cevap:**

```
🐾 Pamuk aşı geçmişi:
- Kuduz Aşısı: 15.11.2025 (Sonraki doz: 15.11.2026)
- Karma Aşı: 10.06.2025 (Sonraki doz: 10.06.2026)
- Parazit Aşısı: 01.09.2025
```

#### Örnek 2: `UygunSaatler`

**İstek:**

```json
{
  "method": "tools/call",
  "params": {
    "name": "UygunSaatler",
    "arguments": {
      "hizmetId": 1,
      "veterinerId": 1,
      "tarih": "2026-12-10"
    }
  }
}
```

**Cevap:**

```
Uygun saatler: 09:00, 09:30, 10:00, 10:30, 11:00, 14:00, 14:30, 15:00, 16:00
```

#### Örnek 3: `RandevuOlustur` (Veri Yazan Araç)

**İstek:**

```json
{
  "method": "tools/call",
  "params": {
    "name": "RandevuOlustur",
    "arguments": {
      "hayvanAdi": "Pamuk",
      "hizmetId": 1,
      "veterinerId": 1,
      "tarihSaat": "2026-12-10 10:00"
    }
  }
}
```

**Cevap (Başarılı):**

```
Randevu başarıyla oluşturuldu. Onay bekleniyor.
```

**Cevap (Çakışma varsa):**

```
Bu saatte çakışan randevu var (10:00).
```

### 6.5 MCP Inspector Ekran Görüntüsü

![MCP Inspector](screenshots/mcp.png)

> **Not**: Yukarıdaki ekran görüntüsünde MCP Inspector aracılığıyla `AsiTakvimi` aracının çağrılması görülmektedir.

---

## 7. Proje Yapısı

```
VeterinerKlinigi/
├── Controllers/           # MVC ve API controller'ları
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── HizmetController.cs
│   ├── VeterinerController.cs
│   ├── HayvanController.cs
│   ├── AsiKaydiController.cs
│   ├── RandevuController.cs
│   ├── AdminController.cs
│   └── Api/
│       ├── VeterinerApiController.cs
│       ├── AsiApiController.cs
│       └── RaporApiController.cs
├── Data/                  # DbContext ve Seed
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── DTOs/                  # API veri transfer objeleri
├── Enums/                 # Enum tanımları
├── MCP/                   # MCP araçları
│   └── Tools/
│       ├── UygunSaatlerTool.cs
│       ├── AsiTakvimiTool.cs
│       └── RandevuOlusturTool.cs
├── Models/                # Entity sınıfları
├── Services/              # İş katmanı (MVC + API + MCP ortak)
├── Views/                 # Razor view'lar
└── wwwroot/               # Statik dosyalar
```

---

## 8. Kurulum ve Çalıştırma

### 8.1 Gereksinimler

- .NET 8 SDK
- Visual Studio 2022 veya VS Code
- SQLite (otomatik gelir)

### 8.2 Kurulum Adımları

```bash
# 1. Depoyu klonla
git clone https://github.com/fuadaishan30-glitch/VeterinerKlinigi.git

# 2. Proje klasörüne gir
cd VeterinerKlinigi/VeterinerKlinigi

# 3. Paketleri yükle
dotnet restore

# 4. Veritabanını oluştur
dotnet ef migrations add IlkMigration
dotnet ef database update

# 5. Projeyi çalıştır
dotnet run
```

### 8.3 Varsayılan Admin Girişi

- **E-posta**: `ogrencinumarasi@sakarya.edu.tr`
- **Şifre**: `sau`

---

## 9. Yetkilendirme ve Güvenlik

### 9.1 Rol Bazlı Yetkilendirme

| Rol | Yetki |
|-----|-------|
| `Admin` | Tüm CRUD işlemleri + kullanıcı yönetimi |
| `Veteriner` | Sadece kendi randevuları + muayene notu |
| `Uye` | Sadece kendi hayvanları ve randevuları |

### 9.2 Ownership Kontrolü

Bir üye, URL'deki `id` değerini değiştirerek **başka bir üyenin hayvanını veya randevusunu göremez**. Bu kontrol `HayvanService.SahipMi()` metodu ile sağlanır:

```csharp
public async Task<bool> SahipMi(int hayvanId, string kullaniciId)
{
    var h = await _context.Hayvanlar
        .Include(x => x.HayvanSahibi)
        .FirstOrDefaultAsync(x => x.Id == hayvanId);
    return h != null && h.HayvanSahibi!.KullaniciId == kullaniciId;
}
```

---

## 10. Notlar

- Proje **bireysel** olarak geliştirilmiştir.
- Tüm kodlar ve rapor GitHub deposunda mevcuttur.
- **Bağlantı dizesi ve API anahtarları depoya konmamıştır.** (`.gitignore` ile korunmaktadır)
- Proje, Sakarya Üniversitesi Web Programlama dersi kapsamında hazırlanmıştır.

---

## 📄 Lisans

Bu proje eğitim amaçlıdır. Ticari kullanım için uygun değildir.

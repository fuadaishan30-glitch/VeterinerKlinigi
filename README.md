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

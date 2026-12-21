# SulyEcom

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4)
![EF Core 8](https://img.shields.io/badge/EF%20Core-8.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927)

SulyEcom, .NET 8 ve Clean Architecture ile geliştirilmiş bir e-ticaret REST API'sidir. Ürün, kategori, sepet, kupon ve sipariş süreçlerini; üyelik işlemlerini ve mağaza yönetimini tek bir API altında toplar. Üyeler gibi misafirler de sipariş verebilir.

## İçindekiler

- [Özellikler](#özellikler)
- [Teknolojiler](#teknolojiler)
- [Mimari](#mimari)
- [Kurulum](#kurulum)
- [Yapılandırma](#yapılandırma)
- [API Kullanımı](#api-kullanımı)
- [Uç Noktalar](#uç-noktalar)
- [Sipariş Akışı](#sipariş-akışı)
- [Yol Haritası](#yol-haritası)

## Özellikler

**Mağaza**
- Filtreleme, sıralama ve sayfalama destekli ürün listesi
- İki seviyeli kategori yapısı; ana kategori sayfasında alt kategorilerin ürünleri de listelenir
- Ürün bazında sabit tutar veya yüzde indirim
- Admin onayından geçen ürün yorumları ve onaylı yorumlardan hesaplanan ürün puanı
- Slider ve site ayarları

**Üyelik**
- JWT ile giriş, refresh token ile oturum yenileme
- Profil, şifre ve adres yönetimi
- Sepet, istek listesi ve sipariş geçmişi

**Sipariş ve kupon**
- Üye ve misafir siparişi
- Sepet tutarının sunucuda yeniden hesaplanıp doğrulanması
- Tarih, kullanım limiti, minimum sepet tutarı, üyelik ve kategori kısıtlı kuponlar
- Eş zamanlı siparişlerde fazla satışı engelleyen stok düşümü
- İptal ve iade durumunda stoğun geri eklenmesi

**Yönetim**
- Ürün, kategori, kupon, slider, yorum ve sipariş yönetimi
- Çoklu ürün görseli yükleme; her görsel için 1200, 600 ve 200 piksellik WebP üretimi

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Platform | .NET 8, ASP.NET Core Web API |
| Veritabanı | SQL Server, Entity Framework Core 8 |
| Kimlik doğrulama | JWT Bearer, BCrypt.Net |
| Doğrulama | FluentValidation |
| Nesne eşleme | AutoMapper |
| Filtreleme ve sayfalama | Gridify |
| Servis kaydı | Scrutor |
| Görsel işleme | SkiaSharp |
| Önbellek | IMemoryCache |
| API dokümantasyonu | Swagger (Swashbuckle) |

## Mimari

Proje dört katmandan oluşur. Bağımlılıklar içe doğrudur; iş kuralları veritabanını veya web katmanını bilmez.

```mermaid
flowchart LR
    API[SulyEcom.API] --> Persistence[SulyEcom.Persistence]
    API --> Application[SulyEcom.Application]
    Persistence --> Application
    Application --> Domain[SulyEcom.Domain]
```

| Katman | Sorumluluk |
|---|---|
| `SulyEcom.Domain` | Entity'ler, enum'lar ve sabitler |
| `SulyEcom.Application` | Servisler, DTO'lar, istek modelleri, doğrulama kuralları ve arayüzler |
| `SulyEcom.Persistence` | EF Core, repository'ler, migration'lar, JWT, önbellek ve dosya işlemleri |
| `SulyEcom.API` | Controller'lar, doğrulama filtresi ve hata yönetimi |

```text
SulyEcom
├── SulyEcom.API
│   ├── Controllers
│   ├── Exceptions
│   └── Filters
├── SulyEcom.Application
│   ├── DTO
│   ├── Features
│   ├── Interfaces
│   ├── Mapping
│   ├── Models
│   └── Validators
├── SulyEcom.Domain
│   ├── Constants
│   ├── Entities
│   └── Enums
└── SulyEcom.Persistence
    ├── Authorization
    ├── Cache
    ├── DataAccess
    │   ├── Configurations
    │   ├── Interceptors
    │   ├── Migrations
    │   ├── Repositories
    │   └── UnitOfWork
    └── Files
```

Öne çıkan yaklaşımlar:

- **Repository ve Unit of Work:** Veri erişimi repository'lerde toplanır, kayıt ve transaction yönetimi Unit of Work üzerinden yapılır.
- **Soft delete:** Silinen kayıtlar veritabanında kalır, global query filter ile sorgulardan çıkarılır.
- **Audit:** Oluşturma ve güncelleme tarihleri interceptor ile otomatik yazılır.
- **Etiketli önbellek:** Listeler bellekte tutulur, ilgili kayıt değiştiğinde etikete göre temizlenir.
- **Ortak cevap yapısı:** Servisler `BaseResult` döner, istekler servise ulaşmadan doğrulanır.

## Kurulum

### Gereksinimler

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) veya üzeri
- SQL Server veya SQL Server LocalDB

### 1. Projeyi indirin

```bash
git clone https://github.com/CihanSulu/SulyEcom---.NET-Clean-Architecture-Ecommerce-Project.git SulyEcom
cd SulyEcom
```

### 2. JWT anahtarını tanımlayın

Kendi anahtarınızı user-secrets ile ekleyin. Anahtar en az 32 karakter olmalıdır.

```bash
dotnet user-secrets init --project SulyEcom.API
dotnet user-secrets set "JwtSettings:Secret" "<en-az-32-karakterlik-anahtar>" --project SulyEcom.API
```

### 3. Veritabanını oluşturun

Varsayılan bağlantı LocalDB üzerindeki `SulyEcom` veritabanını kullanır. Farklı bir sunucu için [Yapılandırma](#yapılandırma) bölümüne bakın.

```bash
dotnet tool install --global dotnet-ef --version 8.0.33
dotnet ef database update --project SulyEcom.Persistence --startup-project SulyEcom.API
```

Visual Studio kullanıyorsanız Package Manager Console'da başlangıç projesini `SulyEcom.API`, varsayılan projeyi `SulyEcom.Persistence` seçip `Update-Database` komutunu çalıştırabilirsiniz.

### 4. İl ve ilçeleri yükleyin

Adres ve sipariş kayıtları il ve ilçe tablolarını kullanır. Bu tablolar migration sonrasında boş gelir. İl numarası olarak plaka kodu kullanılır.

```sql
INSERT INTO tbl_location_cities (city_id, city_name) VALUES (34, N'İstanbul');
INSERT INTO tbl_location_districts (district_id, district_city_id, district_name) VALUES (1421, 34, N'Kadıköy');
```

### 5. Uygulamayı çalıştırın

```bash
dotnet run --project SulyEcom.API --launch-profile https
```

Swagger arayüzü: <https://localhost:7295/swagger>

### 6. Admin kullanıcısı oluşturun

`POST /api/User/register` ile kayıt olduktan sonra kullanıcının rolünü güncelleyin ve yeniden giriş yapın.

```sql
UPDATE tbl_users SET user_role = 2 WHERE user_email = 'admin@example.com';
```

## Yapılandırma

Ayarlar `SulyEcom.API/appsettings.json` dosyasındadır. Gizli değerleri bu dosyaya yazmak yerine user-secrets veya ortam değişkeni kullanın.

| Ayar | Ortam değişkeni | Açıklama |
|---|---|---|
| `ConnectionStrings:DefaultConnectionString` | `ConnectionStrings__DefaultConnectionString` | SQL Server bağlantısı |
| `JwtSettings:Secret` | `JwtSettings__Secret` | Token imzalama anahtarı |
| `JwtSettings:Issuer` | `JwtSettings__Issuer` | Token'ı üreten adres |
| `JwtSettings:Audience` | `JwtSettings__Audience` | Token'ı kullanan adres |
| `JwtSettings:AccessTokenExpirationMinutes` | `JwtSettings__AccessTokenExpirationMinutes` | Access token süresi (varsayılan 30 dakika) |
| `JwtSettings:RefreshTokenExpirationDays` | `JwtSettings__RefreshTokenExpirationDays` | Refresh token süresi (varsayılan 7 gün) |

Yüklenen görseller `SulyEcom.API/wwwroot/uploads` klasöründe saklanır ve `/uploads` adresinden sunulur.

Uygulama Linux üzerinde çalışacaksa görsel işleme için şu paket de eklenmelidir:

```bash
dotnet add SulyEcom.Persistence package SkiaSharp.NativeAssets.Linux.NoDependencies --version 4.159.0
```

## API Kullanımı

### Kimlik doğrulama

`POST /api/User/login` cevabındaki `accessToken` değerini isteklerin `Authorization` başlığına ekleyin.

```http
Authorization: Bearer <accessToken>
```

Token süresi dolduğunda `POST /api/User/refreshtoken` ile yeni token alınır.

### Cevap yapısı

Bütün uç noktalar aynı yapıda cevap döner.

```json
{
  "results": [
    { "value": 1, "name": "Fixed" },
    { "value": 2, "name": "Percentage" }
  ],
  "statu": true,
  "statuCode": 200,
  "message": ""
}
```

Doğrulama hatalarında `results` alanında hatalı alanlar listelenir.

```json
{
  "results": [
    { "field": "EmailAdress", "error": "Hatalı e-mail adres formatı" }
  ],
  "statu": false,
  "statuCode": 400,
  "message": "Validasyon hatası"
}
```

### Filtreleme, sıralama ve sayfalama

Sayfalı uç noktalar `Page`, `PageSize`, `Filter` ve `OrderBy` parametrelerini alır. Filtre söz dizimi [Gridify](https://alirezanet.github.io/Gridify/) kurallarına uyar.

```http
GET /api/Products?Page=1&PageSize=20&Filter=ProductPrice>100,ProductIsPopular=true&OrderBy=ProductPrice desc
```

## Uç Noktalar

Yetki sütunu: **Herkes** token gerektirmez, **Üye** giriş yapmış kullanıcı ister, **Admin** yalnızca yöneticilere açıktır.

### Ürünler

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Products` | Ürün listesi | Herkes |
| GET | `/api/Products/{Id}` | Ürün detayı | Herkes |
| POST | `/api/Products` | Ürün ekleme | Admin |
| PUT | `/api/Products/{Id}` | Ürün güncelleme | Admin |
| DELETE | `/api/Products/{Id}` | Ürün silme | Admin |
| POST | `/api/Products/{Id}/discounts` | İndirim ekleme | Admin |
| DELETE | `/api/Products/{Id}/discounts/{DiscountID}` | İndirim silme | Admin |
| POST | `/api/Products/{Id}/images` | Görsel yükleme | Admin |
| PATCH | `/api/Products/{Id}/images/ranking` | Görsel sıralama | Admin |
| PATCH | `/api/Products/{Id}/images/{ImageID}/cover` | Kapak görseli seçme | Admin |
| DELETE | `/api/Products/{Id}/images/{ImageID}` | Görsel silme | Admin |

### Yorumlar

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Products/{Id}/comments` | Onaylı yorumlar | Herkes |
| POST | `/api/Products/{Id}/comments` | Yorum gönderme | Herkes |
| GET | `/api/Products/comments/pending` | Onay bekleyen yorumlar | Admin |
| PATCH | `/api/Products/comments/{CommentID}/approve` | Yorum onaylama | Admin |
| DELETE | `/api/Products/comments/{CommentID}` | Yorum silme | Admin |

### Kategoriler

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Categories` | Kategoriler ve alt kategorileri | Herkes |
| GET | `/api/Categories/{Id}` | Kategori ve ürünleri | Herkes |
| POST | `/api/Categories` | Kategori ekleme | Admin |
| PUT | `/api/Categories/{Id}` | Kategori güncelleme | Admin |
| DELETE | `/api/Categories/{Id}` | Kategori silme | Admin |

### Siparişler

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| POST | `/api/Orders` | Sipariş oluşturma | Herkes |
| GET | `/api/Orders` | Tüm siparişler | Admin |
| GET | `/api/Orders/{Id}` | Sipariş detayı | Admin |
| PATCH | `/api/Orders/{Id}/type` | Sipariş durumu güncelleme | Admin |

### Kuponlar

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Coupons/{CouponName}` | Kupon sorgulama | Herkes |
| GET | `/api/Coupons` | Kupon listesi | Admin |
| POST | `/api/Coupons` | Kupon ekleme | Admin |
| PUT | `/api/Coupons/{Id}` | Kupon güncelleme | Admin |
| DELETE | `/api/Coupons/{Id}` | Kupon silme | Admin |
| GET | `/api/Coupons/{Id}/logs` | Kupon kullanım kayıtları | Admin |

### Üyelik

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| POST | `/api/User/register` | Kayıt | Herkes |
| POST | `/api/User/login` | Giriş | Herkes |
| POST | `/api/User/refreshtoken` | Token yenileme | Herkes |
| POST | `/api/User/forgot-password` | Şifre sıfırlama talebi | Herkes |
| GET | `/api/User/forgot-password/{Key}` | Sıfırlama anahtarını kontrol etme | Herkes |
| PATCH | `/api/User/forgot-password/{Key}` | Yeni şifre belirleme | Herkes |
| GET | `/api/User/profile` | Profil bilgileri | Üye |
| PUT | `/api/User/profile` | Profil güncelleme | Üye |
| PATCH | `/api/User/password` | Şifre değiştirme | Üye |

### Üye işlemleri

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/User/cart` | Sepet | Üye |
| POST | `/api/User/cart` | Sepete ekleme ve güncelleme | Üye |
| DELETE | `/api/User/cart/{ProductID}` | Sepetten çıkarma | Üye |
| GET | `/api/User/wishlist` | İstek listesi | Üye |
| POST | `/api/User/wishlist/{ProductID}` | İstek listesine ekleme | Üye |
| DELETE | `/api/User/wishlist/{ProductID}` | İstek listesinden çıkarma | Üye |
| GET | `/api/User/address` | Adres listesi | Üye |
| GET | `/api/User/address/{Id}` | Adres detayı | Üye |
| POST | `/api/User/address` | Adres ekleme | Üye |
| PUT | `/api/User/address/{Id}` | Adres güncelleme | Üye |
| DELETE | `/api/User/address/{Id}` | Adres silme | Üye |
| GET | `/api/User/orders` | Sipariş geçmişi | Üye |
| GET | `/api/User/orders/{OrderCode}` | Sipariş detayı | Üye |

### Slider ve site ayarları

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Sliders` | Slider listesi | Herkes |
| POST | `/api/Sliders` | Slider ekleme | Admin |
| PUT | `/api/Sliders/{Id}` | Slider güncelleme | Admin |
| PATCH | `/api/Sliders/ranking` | Slider sıralama | Admin |
| DELETE | `/api/Sliders/{Id}` | Slider silme | Admin |
| GET | `/api/SiteConfigs` | Site ayarları | Herkes |
| POST | `/api/SiteConfigs` | Site ayarlarını kaydetme | Admin |
| DELETE | `/api/SiteConfigs/{Type}` | Logo veya favicon silme (`Logo1`, `Logo2`, `Favicon`) | Admin |

### Yardımcı veriler

| Metot | Adres | Açıklama | Yetki |
|---|---|---|---|
| GET | `/api/Locations` | İller | Herkes |
| GET | `/api/Locations/{CityID}` | İlin ilçeleri | Herkes |
| GET | `/api/Enums/discount-types` | İndirim tipleri | Herkes |
| GET | `/api/Enums/payment-types` | Ödeme tipleri | Herkes |
| GET | `/api/Enums/comment-stars` | Yorum yıldızları | Herkes |
| GET | `/api/Enums/user-roles` | Kullanıcı rolleri | Herkes |
| GET | `/api/Enums/order-types` | Sipariş durumları | Üye |

## Sipariş Akışı

1. Ürünlerin varlığı ve stok miktarı kontrol edilir.
2. Seçilen ilçenin seçilen ile ait olduğu doğrulanır.
3. Birim fiyatlar, ürün indirimleriyle birlikte veritabanından hesaplanır.
4. Kupon gönderildiyse geçerliliği kontrol edilir ve indirimi uygulanır.
5. Hesaplanan tutar istekteki tutarla karşılaştırılır, fark varsa sipariş reddedilir.
6. Stok düşümü, sipariş, sipariş kalemleri ve kupon kaydı tek transaction içinde yazılır.

Stok, koşullu tek bir `UPDATE` sorgusuyla düşülür. Aynı anda gelen siparişlerden stoğa yetişemeyenin bütün işlemleri geri alınır.

## Yol Haritası

- Şifre sıfırlama bağlantısının e-posta ile gönderilmesi
- Online ödeme entegrasyonu (şu an kapıda ödeme destekleniyor)
- Birim ve entegrasyon testleri

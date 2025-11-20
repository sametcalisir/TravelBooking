# Tur Rezervasyon Sistemi

Kullanıcıların, admin tarafından oluşturulan gezi turlarını görüntüleyebildiği ve rezervasyon yapabildiği bir web uygulamasıdır. Kullanıcılar çeşitli turları inceleyebilir, detaylarını görüntüleyebilir ve tercih ettikleri turları rezerve edebilirler.

ASP.NET Core MVC 5.0 ile geliştirilen bu uygulamada, Entity Framework Code First yaklaşımı ve N katmanlı mimari kullanılarak CRUD işlemleri etkili bir şekilde gerçekleştirilmektedir.

## Kullanılan Teknolojiler

- ASP.NET Core 5.0 MVC
- Entity Framework Core (Code First)
- MSSQL Server
- ASP.NET Core Identity
- Fluent Validation
- LINQ
- Bootstrap 5
- HTML5, CSS3, JavaScript
- AJAX

## Teknik Özellikler

- N Katmanlı Mimari Yapısı
- Repository Tasarım Deseni
- PagedList ile sayfalama yapısı
- Fluent Validation ile doğrulama
- Identity ile kullanıcı ve rol işlemleri

### Admin Paneli

- Profil düzenleme işlemleri
- Tüm turlar üzerinde CRUD işlemleri
- Rezervasyonları görüntüleme ve takip etme
- Site üzerindeki tüm yorumları görüntüleme
- Kullanıcıları görüntüleme
- Rehberler üzerinde CRUD işlemleri ve Aktif/Pasif yapma özelliği
- AJAX ile tur üzerinde CRUD işlemler
- Site üzerindeki verilerde CRUD işlemleri
- Kullanıcı ve rol yönetimi

### Kullanıcı Paneli

- Profil yönetimi
- Aktif turları görüntüleme
- Rezervasyon oluşturma
- Bekleyen/Geçmiş rezervasyonlar
- Tur detayları ve yorumlar

## Ekran Görüntüleri

![Anasayfa](./screenshots/home.PNG)

![İletişim](./screenshots/contact.PNG)

![Footer](./screenshots/footer.PNG)

![404](./screenshots/error-page.PNG)

![Rotalar](./screenshots/route.PNG)

![Popüler Tur Rotaları](./screenshots/populer-tour-routes.PNG)

![Rehberler](./screenshots/guide.PNG)

![Müşteri Yorumları](./screenshots/testimonials.PNG)

![Tur Detayları](./screenshots/tour-detail.PNG)

![Tur Detay Yorumları](./screenshots/tour-detail-comments.PNG)

![Login](./screenshots/login.PNG)

![Signup](./screenshots/signup.PNG)

## Admin Paneli

![Admin Paneli](./screenshots/admin-layout/user-list.PNG)

![Admin Paneli](./screenshots/admin-layout/user-list-2.PNG)

![Admin Paneli](./screenshots/admin-layout/guide-list.PNG)

![Admin Paneli](./screenshots/admin-layout/tour-routes.PNG)

![Admin Paneli](./screenshots/admin-layout/reservation-list.PNG)

![Admin Paneli](./screenshots/admin-layout/role-list.PNG)

![Admin Paneli](./screenshots/admin-layout/role-assignment.PNG)

![Admin Paneli](./screenshots/admin-layout/user-past-reservations.PNG)

![Admin Paneli](./screenshots/admin-layout/comments.PNG)

![Admin Paneli](./screenshots/admin-layout/tour-creation.PNG)

## Kurulum

### Gereksinimler

- .NET 5.0 SDK
- SQL Server
- Visual Studio 2019/2022 veya VS Code

### Kurulum Adımları

1. Projeyi klonlayın

```bash
git clone https://github.com/sametcalisir/TravelBooking.git
```

2. `DataAccessLayer/Context.cs` dosyasında connection string'i güncelleyin

3. Package Manager Console'dan migration'ları çalıştırın:

```bash
Update-Database
```

## Lisans

Bu proje, tamamen kişisel öğrenme amacıyla oluşturulmuştur ve herhangi bir lisans altında değildir.

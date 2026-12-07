# CampusTech

ASP.NET Core MVC mimarisini, Entity Framework Core veritabanı işlemlerini ve temel web geliştirme tekniklerini uygulamalı olarak öğrenmek ve pekiştirmek amacıyla geliştirdiğim teknoloji ve ekipman kataloğu projesidir.

## Neler Uyguladım?
- **MVC & Veritabanı Yapısı:** `Devices`, `Categories` ve `Home` için ayrı Controller, Model ve View katmanları oluşturdum; `DataContext` üzerinden Entity Framework Core ile veritabanı bağlantısını ve veri sorgulamayı entegre ettim.
- **Modüler Partial View Mimarisi:** `_navbar`, `_HeroSlider`, `_DeviceCard`, `_CategoryCard` ve `_footer` bileşenlerini `Views/Shared/Partials` altında toplayarak tekrar kullanılabilir ve düzenli bir sayfa yapısı kurdum.
- **Razor Sözdizimi & Filtreleme:** `@foreach` ve `@if` kullanarak ana sayfada öne çıkan ve stokta bulunan ürünleri (`IsFeatured`, `Stock > 0`) listeledim; kartlarda aktiflik (`IsActive`) ve stok durumu (`Stock == 0`) rozetlerini ekrana yansıttım.
- **Routing ve Detay Sayfaları:** Ürün ve kategori detay sayfalarına `id` parametresiyle yönlendirme, breadcrumb navigasyonu ve `null` güvenliği ekledim.
- **Arayüz & Merkezi Stil Yönetimi:** Bootstrap 5 ve tek merkezli `wwwroot/css/style.css` (`--ct-*` CSS değişkenleri) ile tutarlı, responsive bir vitrin arayüzü oluşturdum.

## Geliştirme Durumu
Bu sürümde temel MVC iskeleti, veritabanından veri çekme/filtreleme işlemleri ve arayüz vitrini tamamlanmıştır. Bir sonraki adımda `Device` ve `Category` tabloları arasında bire-çok (1-N) ilişki kurulması, kategoriye göre ürün filtreleme ve yönetim paneli CRUD işlemleri eklenecektir.
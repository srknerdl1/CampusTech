# CampusTech

ASP.NET Core MVC mimarisini, Entity Framework Core veritabanı işlemlerini ve temel web geliştirme tekniklerini uygulamalı olarak öğrenmek ve pekiştirmek amacıyla geliştirdiğim teknoloji ve ekipman kataloğu projesidir.

## Neler Uyguladım?
- **MVC & İlişkisel Veritabanı Yapısı:** `Devices`, `Categories`, `Sliders` ve `Home` katmanlarını oluşturdum; `Device` ve `Category` tabloları arasında bire-çok (1-N) ilişki kurarak Entity Framework Core ve MySQL üzerinden veri yönetimini sağladım.
- **ViewComponent & Partial View Mimarisi:** Veritabanından bağımsız veri çeken `Slider` ve `CategoryMenu` ViewComponent'leri ile tekrar kullanılabilir arayüz kartlarını (`_DeviceCard`, `_CategoryCard`, `_navbar`, `_footer`) modüler hale getirdim.
- **Dinamik Filtreleme & Benzer Ürünler:** Kategori seçimine göre ürün listeleme (`Devices/List/{id}`) ve ürün detay sayfasında aynı kategorideki stokta bulunan benzer cihazları önerme yapısını ekledim.
- **Razor Sözdizimi & Routing:** `@foreach`, `@for` ve `@if` kontrolleriyle aktiflik (`IsActive`), öne çıkan ürünler (`IsFeatured`) ve stok durumu (`Stock == 0`) rozetlerini dinamik olarak ekrana yansıttım.
- **Arayüz & Merkezi Stil Yönetimi:** Bootstrap 5 ve tek merkezli `wwwroot/css/style.css` (`--ct-*` CSS değişkenleri) ile tutarlı, responsive bir vitrin arayüzü oluşturdum.

## Geliştirme Durumu
Bu sürümde veritabanı ilişkileri, dinamik ViewComponent yapıları, kategori bazlı filtreleme ve benzer ürün önerileri tamamlanmıştır. Bir sonraki aşamada HTML/Tag Helper formları, veri doğrulama (Validation) ve yönetim paneli CRUD (Ekleme, Güncelleme, Silme) işlemleri geliştirilecektir.
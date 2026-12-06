# CampusTech

ASP.NET Core MVC mimarisini ve temel web geliştirme tekniklerini uygulamalı olarak öğrenmek ve pekiştirmek amacıyla geliştirdiğim teknoloji ve ekipman kataloğu projesidir.

## Neler Uyguladım?
- **MVC Yapısı:** `Devices` ve `Categories` için ayrı Controller, Model ve View katmanları oluşturdum.
- **Partial View Kullanımı:** `_DeviceCard` ve `_CategoryCard` bileşenleri ile tekrar kullanılabilir kart tasarımları yaptım.
- **Razor Sözdizimi:** `@foreach` ve `@if` kullanarak aktiflik (`IsActive`), öne çıkan ürünler (`IsFeatured`) ve stok durumu (`Stock == 0`) kontrollerini ekrana yansıttım.
- **Routing ve Detay Sayfaları:** Ürün ve kategori detay sayfalarına `id` parametresiyle yönlendirme ve `null` güvenliği ekledim.
- **Arayüz:** Bootstrap kullanarak düzenli ve uyumlu bir sayfa yerleşimi kurguladım.

## Geliştirme Durumu
Bu sürüm projenin veritabanı öncesi temel MVC iskeletini içermektedir. Bir sonraki adımda Entity Framework Core ile veritabanı bağlantısı, tablo ilişkileri ve CRUD işlemleri eklenecektir.

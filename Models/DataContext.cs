using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusTech.Models;

public class DataContext : IdentityDbContext<AppUser, AppRole, int>
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        
    }
    public DbSet<Slider> Sliders { get; set; }
   public DbSet<Device> Urunler { get; set; }
   public DbSet<Category> Kategoriler { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Slider>().HasData(
            new Slider{
        Id = 1,
        Title = "Kurulumlar",
        Description = "Uzun çalışma seansları için net görüntü, sessiz anahtar ve ergonomik çözümler.",
        ImageUrl = "slider-1.jpeg",
        Index = 1,
        IsActive = true
    },
    new Slider
    {
        Id = 2,
        Title = "Kampüs & Laboratuvar Ekipmanları",
        Description = "Kodlama, donanım projeleri ve günlük taşınabilirlik için seçilmiş çevre birimleri.",
        ImageUrl = "slider-2.jpeg",
        Index = 2,
        IsActive = true
    },
    new Slider
    {
        Id = 3,
        Title = "Yüksek Performanslı Bağlantı",
        Description = "Çoklu ekran ve hızlı veri aktarımı için USB-C hub ve görüntüleme çözümleri.",
        ImageUrl = "slider-3.jpeg",
        Index = 3,
        IsActive = true
    }
        );

        modelBuilder.Entity<Device>().HasData(
           
    new Device
    {
        Id = 1,
        Title = "Mekanik Klavye (TKL)",
        Description = "Sessiz switch yapısına sahip, yazılım ve günlük çalışma odaklı kompakt mekanik klavye.",
        Price = 2450,
        ImageUrl = "1.jpg",
        Stock = 14,
        IsActive = true,
        IsFeatured = true,
        CategoryId=1
    },
    new Device
    {
        Id = 2,
        Title = "27 inç IPS Monitör",
        Description = "Geniş görüş açısı ve net görüntü kalitesi sunan, kodlama ve sunumlar için ideal monitör.",
        Price = 7800,
        ImageUrl = "2.jpg",
        Stock = 6,
        IsActive = true,
        IsFeatured = true,
        CategoryId=2
    },
    new Device
    {
        Id = 3,
        Title = "Stüdyo Kulak Üstü Kulaklık",
        Description = "Kütüphane ve laboratuvar ortamında odaklanmayı destekleyen, rahat pedli kulaklık.",
        Price = 3200,
        ImageUrl = "3.jpg",
        Stock = 8,
        IsActive = true,
        IsFeatured = false,
        CategoryId=3
    },
     new Device
    {
        Id = 4,
        Title = "Kablosuz Ergonomik Mouse",
        Description = "Uzun süreli kullanımda bilek yorgunluğunu azaltan, çift mod bağlantılı kablosuz mouse.",
        Price = 1650,
        ImageUrl = "4.jpg",
        Stock = 20,
        IsActive = true,
        IsFeatured = false,
        CategoryId=1
    },
    new Device {
        Id = 5,
        Title = "USB-C Çoklu Bağlantı İstasyonu",
        Description = "HDMI, USB-A ve kart okuyucu portlarını tek kablo üzerinden sunan hub adaptör.",
        Price = 1900,
        ImageUrl = "5.jpg",
        Stock = 0,
        IsActive = false,
        IsFeatured = true,
        CategoryId=4
    },
    new Device
    {
        Id = 6,
        Title = "Dijital Çizim Tableti",
        Description = "Basınca duyarlı kalemiyle eskiz, diyagram ve not alma çalışmaları için grafik tablet.",
        Price = 4100,
        ImageUrl = "6.jpg",
        Stock = 0,
        IsActive = false,
        IsFeatured = false,
        CategoryId=2
    }

            
        );
        modelBuilder.Entity<Category>().HasData(
          
        new Category
        {
            Id = 1,
            Name = "Klavye & Mouse",
            Description = "Mekanik klavyeler, kablosuz mouselar ve masaüstü çalışma ekipmanları.",
            IsActive = true
        },
        new Category
        {
            Id = 2,
            Name = "Monitör & Görüntü",
            Description = "Kod yazma, tasarım ve çoklu ekran kurulumları için monitörler.",
            IsActive = true
        },
        new Category
        {
            Id = 3,
            Name = "Ses & Kulaklık",
            Description = "Odaklanma, çevrimiçi toplantı ve atölye sunumları için ses ekipmanları.",
            IsActive = true
        },
        new Category
        {
            Id = 4,
            Name = "Ağ & Bağlantı",
            Description = "USB-C hub, adaptör, kablo ve laboratuvar bağlantı donanımları.",
            IsActive = false
        }  
 
            
        );
    }
}
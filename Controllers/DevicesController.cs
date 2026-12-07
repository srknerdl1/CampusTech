using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

public class DevicesController : Controller
{

    List<Device> urunler=new List<Device>
    {
      new Device
    {
        Id = 1,
        Title = "Mekanik Klavye (TKL)",
        Description = "Sessiz switch yapısına sahip, yazılım ve günlük çalışma odaklı kompakt mekanik klavye.",
        Price = 2450,
        ImageUrl = "1.jpg",
        Stock = 14,
        IsActive = true,
        IsFeatured = true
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
        IsFeatured = true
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
        IsFeatured = false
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
        IsFeatured = false
    },
    new Device {
        Id = 5,
        Title = "USB-C Çoklu Bağlantı İstasyonu",
        Description = "HDMI, USB-A ve kart okuyucu portlarını tek kablo üzerinden sunan hub adaptör.",
        Price = 1900,
        ImageUrl = "5.jpg",
        Stock = 0,
        IsActive = false,
        IsFeatured = true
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
        IsFeatured = false
    }
    };
    public ActionResult Index()
    {
        return View(urunler);
    }

    public ActionResult list()
    {
        return View(urunler);
    }
    public ActionResult details(int id)
    {
        Device? urun =urunler.Where(i=>i.Id==id).FirstOrDefault();
            
            return View(urun);
    }
}
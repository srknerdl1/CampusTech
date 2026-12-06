using CampusTech.Models;
using Microsoft.AspNetCore.Mvc;

namespace CampusTech.Controllers;

public class CategoriesController : Controller
{
    List<Category> kategoriler=new List<Category>
    {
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
    };
    public ActionResult Index()
    {
        return View(kategoriler);
    }
    
    public ActionResult List()
    {
        return View(kategoriler);
    }
    public ActionResult Details(int id)
    {
        Category? kategori=kategoriler.Where(i=>i.Id==id).FirstOrDefault();
        return View(kategori);
    }
}